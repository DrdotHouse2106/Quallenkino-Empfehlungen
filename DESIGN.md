# Local Recommendations - Design Document

**Stand:** 12.66.0 – this document describes the recommendation pipeline; all other modules are described in README.md  
**Target:** Jellyfin 12.x, .NET 10.0  
**License:** GPLv3


> **Architecture change in 12.2.0:** Recommendations are no longer exposed through per-user symlink libraries.
> The refresh task stores recommended item IDs per user (`RecommendationStore`, `plugins/LocalRecs/recommendations.json`),
> and `HomeScreenSectionsIntegration` registers two sections with the Home Screen Sections plugin
> (`PluginInterface.RegisterSection` via reflection, payload as Newtonsoft `JObject` from HSS's load context).
> HSS invokes `RecommendationSectionHandler.GetMovieResults/GetSeriesResults` with the authenticated user ID;
> the handler returns DTOs of the real library items, filtered by visibility and watch state at request time.
> `LegacyLibraryCleanup` removes libraries whose locations lie in `plugins/LocalRecs/virtual-libraries` and deletes that folder.
> A channel (`IChannel`) was evaluated and rejected: channel items are separate entities
> (`ChannelManager.GetChannelItemEntityAsync`), so they would duplicate watch state just like the symlinks.
> The sections on virtual libraries and play status sync were removed from this document in 12.66.0.
>
> **Live TV (12.3.0):** `LiveTvTrackingService` subscribes to `ISessionManager.PlaybackStart/Progress/Stopped`.
> Live TV playback reports the channel (`LiveTvChannel`); `LiveTvWatchTracker` attributes the elapsed time between two reports
> (gaps > 5 min are ignored, paused time is not counted) to the program running on that channel, splitting at program boundaries.
> Minutes per user and broadcast are kept in `LiveTvWatchStore` (`livetv-history.json`, metadata copied because EPG entries expire).
> `LiveTvRecommendationService` builds a `TvInterestProfile` (genre/title/people weights from live minutes and library history),
> scores the programs of the next hours and returns one airing per title for the section "Heute im TV für dich" (`LiveTvSectionHandler`).
> Titles watched live long enough are mapped to library items with the same normalized title and added as watch records in `UserProfileService`.

## Overview

Local Recommendations is a Jellyfin server plugin that generates personalized, per-user content recommendations based entirely on local watch history and metadata similarity. The plugin prioritizes privacy, performance, and compatibility across all Jellyfin clients.

**Core Principles:**
- **Privacy-first:** All computation happens locally; optional outside requests send title IDs only
- **Per-user personalization:** Each user gets recommendations tailored to their viewing history
- **Content-based filtering:** Uses TF-IDF embeddings and cosine similarity for item matching
- **Universal compatibility:** Works on all Jellyfin clients (web, mobile, Roku, etc.)

## Architecture

### High-Level Design

The plugin follows a **layered architecture** with clear separation of concerns:

```
┌─────────────────────────────────────────────────────────┐
│              Jellyfin User Interface                     │
│    (Home rows, Web start page, TV apps, Config UI)      │
└─────────────────────────────────────────────────────────┘
                          │
┌─────────────────────────────────────────────────────────┐
│                   Plugin Layer                           │
│  ┌─────────────────┐  ┌─────────────────────────────┐  │
│  │ Scheduled Tasks │  │   Recommendation Store      │  │
│  │ - Refresh Task  │  │   - Item IDs per user       │  │
│  │ - Benchmark     │  │   - recommendations.json    │  │
│  └─────────────────┘  └─────────────────────────────┘  │
│                                                          │
│  ┌──────────────────────────────────────────────────┐  │
│  │      Section Handler / API                       │  │
│  │  - Returns the real library items                │  │
│  │  - Filters visibility and watch state on request │  │
│  │  - Reserve moves up when titles are watched      │  │
│  └──────────────────────────────────────────────────┘  │
│                                                          │
│  ┌──────────────────────────────────────────────────┐  │
│  │    Recommendation Refresh Service                 │  │
│  │  - Pipeline orchestration                        │  │
│  │  - Multi-user coordination                       │  │
│  │  └──────────────────────────────────────────────┘  │
│                                                          │
│  ┌──────────────────────────────────────────────────┐  │
│  │         Recommendation Engine                     │  │
│  │  - Scoring & Ranking                             │  │
│  │  - Cold-start handling                           │  │
│  │  - Candidate filtering                           │  │
│  └──────────────────────────────────────────────────┘  │
│                                                          │
│  ┌──────────────┐  ┌─────────────┐  ┌───────────────┐ │
│  │   Embedding  │  │ User Profile│  │  Vocabulary   │ │
│  │   Service    │  │   Service   │  │    Builder    │ │
│  └──────────────┘  └─────────────┘  └───────────────┘ │
│                                                          │
│  ┌──────────────────────────────────────────────────┐  │
│  │         Library Analysis Service                  │  │
│  │  - Metadata extraction from Jellyfin             │  │
│  │  - Domain model conversion                       │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                          │
┌─────────────────────────────────────────────────────────┐
│              Jellyfin Server APIs                        │
│   ILibraryManager | IUserManager | IUserDataManager    │
└─────────────────────────────────────────────────────────┘
```

### Core Components

#### 1. Recommendation Refresh Service
**Purpose:** Orchestrates the entire recommendation generation pipeline.

**Responsibilities:**
- Coordinates all services to generate fresh recommendations
- Manages the recommendation refresh workflow for all users
- Returns the lists per user; the refresh task stores them in the Recommendation Store
- Provides entry point for scheduled tasks and manual refreshes

**Workflow:**
1. Extract library metadata via Library Analysis Service
2. Build feature vocabularies via Vocabulary Builder
3. Generate embeddings for all items via Embedding Service
4. For each user:
   - Build user profile via User Profile Service
   - Generate recommendations via Recommendation Engine
   - Rerank (ignored titles, genre limit, next parts of movie series) and append a small reserve
5. A user whose computation fails is left out of the result (the task keeps the last good state)

**Key insight:** This service is the "main entry point" that ties together all the domain services into a cohesive recommendation pipeline.

#### 2. Library Analysis Service
**Purpose:** Bridges the gap between Jellyfin's internal data structures and the plugin's domain models.

**Responsibilities:**
- Query Jellyfin's library via `ILibraryManager`
- Extract metadata (genres, actors, directors, tags, ratings, release year)
- Convert Jellyfin BaseItem types to domain models (`MediaItemMetadata`)
- Abstract away Jellyfin-specific types for easier testing

**Output:** List of `MediaItemMetadata` objects containing:
- Item ID and name
- Media type (Movie or Series)
- Genres, actors, directors, tags
- Community rating and release year
- Original Jellyfin path (to skip leftovers of the former virtual libraries)

**Key insight:** By creating a clean abstraction layer (`MediaItemMetadata`), the plugin can be developed and tested independently of Jellyfin's complex internal APIs.

#### 3. Vocabulary Builder
**Purpose:** Build feature vocabularies from library metadata to enable TF-IDF computation.

**Responsibilities:**
- Extract unique features from all library items (genres, actors, directors, tags, decades)
- Compute document frequency for each feature (how many items contain it)
- Apply vocabulary limits to most frequent features (default: top 500 actors/tags)
- Generate `FeatureVocabulary` object with term-to-index mappings

**Algorithm:**
1. Collect all unique terms from library metadata
2. Count document frequency for each term (DF)
3. Sort by frequency and apply limits
4. Assign unique index to each term for vector representation

**Output:** `FeatureVocabulary` containing:
- Term-to-index mappings for all feature types
- Document frequencies for IDF calculation
- Total document count for normalization

**Vocabulary Limits (configurable):**
- Genres: No limit (typically <100 unique)
- Actors: Top 500 by frequency
- Directors: No limit (typically <500 unique)
- Tags: Top 500 by frequency
- Decades: No limit (typically 10-15 unique, e.g., "1960s", "1970s", ..., "2020s", "Unknown")

**Decade Feature:**
- Derived automatically from `ReleaseYear` field (no additional metadata required)
- Format: Decade strings like "1980s", "1990s", "2000s", etc.
- Items without release year are assigned "Unknown" decade
- Provides temporal similarity for era-based recommendations (e.g., 80s action movies, 90s comedies)
- Replaces the previous continuous year normalization feature with categorical decade grouping

**Why limit vocabularies?**
- Reduces embedding dimensionality from 5000+ to ~1200-1500
- Focuses on commonly-appearing actors/tags that matter for recommendations
- Significantly improves memory usage and computation speed
- Rare features (appearing in 1-2 items) provide little value for similarity

#### 4. Embedding Service
**Purpose:** Transform media metadata into numerical vector representations.

**Algorithm:** TF-IDF (Term Frequency-Inverse Document Frequency)
- **Categorical features** (genres, actors, directors, tags, decades): TF-IDF vectors
- **Numerical features** (ratings): Normalized scalars
- **Output:** Fixed-length embedding vector per item (~1200-1500 dimensions)

**Vector Layout:**
```
[Genres (N) | Actors (M) | Directors (P) | Tags (Q) | Decades (~12) | Ratings (2)]
```

**Decade Encoding:**
- Each item is assigned to exactly one decade based on its release year
- Decades are treated as categorical features (like genres or tags)
- Binary TF (present=1, absent=0) with IDF weighting
- Common decades (e.g., 2000s with many items) get lower IDF weights
- Rare decades (e.g., 1920s with few items) get higher IDF weights
- This allows recommendations to favor items from similar time periods

**Why TF-IDF?**
- Emphasizes distinctive features (rare actors/genres/decades) over common ones
- Computationally efficient (linear in library size)
- Interpretable and debuggable
- No training data required (works from day one)

#### 5. User Profile Service
**Purpose:** Aggregate a user's watch history into a single "taste vector."

**Weighting Factors:**
- **Favorites:** 2.0x boost (configurable)
- **Recent watch emphasis:** decay² amplification — `decay × (1 + recentWatchBoost × decay)` — disproportionately amplifies recently watched items without relying on unreliable play count data (default: 1.0, configurable)
- **Recency decay:** Exponential decay with configurable half-life (default: 365 days)

**Output:** Normalized user profile vector (same dimensionality as item embeddings)

**Rating Statistics:**
- Computes average community rating (0-10 scale) and critic rating (0-100 scale) from watched items
- Calculates standard deviation for both rating types to understand user's rating tolerance
- Used for optional rating proximity weighting in recommendation scoring

**Watch History Detection:**
- Only fully-watched items (Played = true) count toward profile
- For movies: item must be fully played
- For series: all episodes must be watched
- Partially watched or abandoned content is excluded from taste profile
- User-configurable minimum watch threshold (default: 3 items)

#### 6. Recommendation Engine
**Purpose:** Score and rank unwatched candidates based on similarity to user profile.

**Candidate Filtering:**
- Excludes fully watched items (Played = true)
- Excludes items with any playback progress (PlaybackPositionTicks > 0)
  - Prevents re-recommending items user is currently watching
  - Auto-removed items can reappear if user marks as unwatched (resets progress to 0)
- Excludes items with insufficient metadata (no genres AND no actors)
  - Ensures reliable similarity scores for TF-IDF/cosine similarity
  - Items must have at least one genre OR at least one actor to be considered
- Excludes abandoned TV series (configurable threshold, default: 90 days since last watched)

**Scoring Algorithm:**
1. Compute cosine similarity between user taste vector and each candidate item embedding
2. Optionally blend with rating proximity score (if enabled):
   - **Rating Proximity:** Measures how close an item's ratings are to the user's average ratings
   - **Community Rating Proximity:** Based on 0-10 scale (e.g., IMDb/TMDb ratings)
   - **Critic Rating Proximity:** Based on 0-100 scale (e.g., Rotten Tomatoes/Metacritic)
   - **Blending:** `final_score = (1 - weight) * cosine_similarity + weight * rating_proximity`
   - **Default:** Disabled (pure content similarity)
   - **When enabled:** Default weight = 0.2 (20% rating proximity, 80% content similarity)
3. Rank candidates by descending similarity score
4. Return top N items (configurable, default: 25)

**Rating Proximity Feature (Optional):**
- **Purpose:** Boosts items with ratings similar to user's viewing history
- **Use case:** Users who prefer highly-rated content get more highly-rated recommendations
- **Calculation:** For each rating type (community/critic), compute proximity as `1 - (max(0, user_avg_rating - item_rating) / scale)`: only titles rated worse than the user's average lose points (since 12.66.0; before, better rated titles were punished too)
- **Fallback:** If item or user lacks ratings, uses neutral value (0.5)
- **Configurable:** Can be enabled/disabled and weight adjusted (0.0 to 1.0) via plugin settings

**Cold-start strategy:**
- Users with <3 watched items receive top-rated content from the library (minimum rating applies)
- Watched and started titles and series with watched episodes are left out
- No personalization until sufficient watch history exists

**Rating Proximity Enhancement:**

The Recommendation Engine supports an optional rating proximity feature that blends content-based similarity with rating-based similarity. This helps users discover items that match both their content preferences and their rating preferences.

**How It Works:**
1. **User Profile Service** computes average ratings from watch history:
   - Average community rating (0-10 scale) from watched items
   - Average critic rating (0-100 scale) from watched items
   - Standard deviation for each rating type (future use)

2. **Recommendation Engine** computes proximity scores:
   - For each candidate item, compute rating difference from user's averages
   - Convert difference to proximity score: `1 - (absolute_difference / scale)`
   - Average community and critic proximities for final rating proximity score
   - If item or user lacks ratings, use neutral value (0.5)

3. **Final Score Blending:**
   - `final_score = (1 - weight) * cosine_similarity + weight * rating_proximity`
   - **weight = 0.0:** Pure content similarity (default)
   - **weight = 0.2:** 80% content, 20% rating proximity (recommended)
   - **weight = 1.0:** Pure rating matching (not recommended)

**Example:**
- User's average community rating: 7.5/10
- Candidate item rating: 8.0/10
- Rating difference: 0.5
- Community proximity: 1 - (0.5 / 10) = 0.95 (very close)
- If content similarity = 0.80 and weight = 0.2:
  - Final score = 0.8 * 0.80 + 0.2 * 0.95 = 0.64 + 0.19 = 0.83

**When to Enable:**
- Users who strongly prefer highly-rated or critically-acclaimed content
- Libraries with comprehensive rating metadata
- Users with consistent rating patterns in their watch history

**When to Disable:**
- Pure content-based recommendations based on genres, actors, directors
- Libraries with sparse or inconsistent rating metadata
- Users with diverse rating tolerances

#### 7. Recommendation Store and Section Handler
**Purpose:** Keep the result of the nightly run and serve it as rows.

- `RecommendationStore` (`plugins/LocalRecs/recommendations.json`): per user the item IDs of the movie and series row plus a small reserve, the reasons („Weil du … gesehen hast“) and the ranking per world. `ReplaceAll` swaps the whole state after a run and keeps the previous entry of users whose computation failed.
- `RecommendationSectionHandler`: resolves the IDs to the real library items for the requesting user, skips items that are gone, not visible, watched or started (series: one batch query for watched episodes), removes duplicates of the same title, cuts to the configured length and lets `BehaviorService` reorder by time of day and recent interest.
- `FeedbackStore`: remembers what was recommended to whom and whether it was watched afterwards (evaluation tab, penalty for long ignored titles).

#### 8. Further Modules
The pipeline above is the core. Around it (each described in README.md): Live TV tracking and „Heute im TV für dich“ (`LiveTv/`), programme guide provider (`Epg/`), worlds (`Worlds/`), banner of the day (`Banner/`), behaviour signals (`Behavior/`), similar titles from TMDB/Trakt (`Similarity/`), movie series (`Collections/`), seasonal and time-based rows (`Seasonal/`, `Moments/`), upcoming and discover (`Upcoming/`, `Discover/`), reminders (`Reminders/`), avatars (`Avatars/`), metadata check (`Metadata/`), year in review with play journal (`YearInReview/`, `docs/kinojahr.md`) and the web module (`Web/`).

#### 9. Scheduled Tasks
**Purpose:** Generate fresh recommendations through scheduled updates.

**Update Model:**
- **Scheduled Task:** Admin-configurable schedule (recommended: daily at 4:00 AM)
- **Manual Refresh:** Available anytime via Scheduled Tasks UI
- **Fresh computation:** Embeddings and recommendations computed from scratch on every run
- **No caching:** Ensures recommendations always reflect current watch history
- **No watch event handling:** Simplicity over real-time updates

**Scheduled Task Flow:**
1. Compute fresh embeddings for all library items
2. Generate recommendations for all enabled users based on current watch history
3. Store the item IDs per user (`recommendations.json`); failed users keep their last good state
4. Record what was recommended for the evaluation, then refresh outside similarity lists, movie series and seasonal keywords

## Jellyfin API Constraints

### What the Plugin Can Do
- ✅ Query library items via `ILibraryManager`
- ✅ Query user data (watch history, favorites) via `IUserDataManager`
- ✅ Create directories in plugin data folder
- ✅ Register scheduled tasks
- ✅ Provide configuration UI (HTML/JavaScript)

### What the Plugin Cannot Do
- ❌ **Inject items into existing libraries** - Libraries are tied to physical directories
- ❌ **Add rows to the stock home screen on its own** - Jellyfin has no plugin hook for that

### Design Workarounds

- **Rows:** registered with the Home Screen Sections plugin (`HomeScreenSectionsIntegration`, via reflection), served to the plugin's own start page for Jellyfin Web (`Web/`, injected with File Transformation) and to TV apps through `/LocalRecs/...` endpoints.
- **No copies of items:** only item IDs are stored; every row returns the real library items, so watch state and metadata are shared.
- **Former design (≤ 12.1.1):** per-user symlink libraries with a play status sync. Removed in 12.2.0 because the copies duplicated watch state and „Continue Watching“ entries.

## Data Flow

### Initial Setup (Automatic)
1. Admin installs plugin and restarts Jellyfin
2. The plugin registers its rows with Home Screen Sections (if installed) and removes leftovers of the former virtual libraries (`LegacyLibraryCleanup`)
3. Recommendations are generated by the daily refresh task (or started manually)

### Recommendation Refresh (Automatic Daily / Manual)
1. Scheduled task triggers Recommendation Refresh Service (default: daily 4:00 AM, or manual); disabled users are skipped
2. Library Analysis Service reads all movies and series and their people (in batches)
3. Vocabulary Builder creates feature vocabularies from library metadata
4. Embedding Service computes TF-IDF vectors for all items
5. For each user:
   - User Profile Service aggregates watch history into taste vector and computes rating statistics
   - Recommendation Engine scores all unwatched candidates using content similarity, rating proximity and outside signals
   - Excludes items with playback progress and series with watched episodes
   - Reranker: ignored titles move back, at most a third of a row per genre, next parts of movie series first, a small reserve behind the row
6. The task stores the item IDs per user in the Recommendation Store. A user whose computation failed keeps the last good state and is named in a warning
7. The rows show the new recommendations at the next request – no library scan

**At request time:** `RecommendationSectionHandler` returns the real library items, drops what is no longer visible, watched or started, and cuts the row to its length.

**Note:** Embeddings are computed fresh on every refresh to ensure recommendations always reflect the current watch history. No caching is performed.

## Performance Considerations

### Target Environment
- **Library size:** 2,000 items (design target)
- **Users:** 2+ users
- **Server:** 10GB RAM, 4 CPU cores (typical NAS)

### Performance Targets
- Full refresh (all users): <2 minutes
- Vocabulary build: <2 seconds
- Item embeddings (2k items): <30 seconds
- User profile (100 watched): <100ms
- Recommendation scoring: <500ms per user
- Peak memory: <100MB

### Optimization Strategies
- **Vocabulary limits:** Top 500 actors/tags by frequency (configurable)
- **Fresh computation:** Embeddings computed on every refresh to ensure recommendations reflect current watch history
- **Batch queries:** user data, played episode counts per series and people are loaded in batches instead of one query per title

### Scalability
- **Up to 10k items:** Expected to work well with default settings
- **10k-30k items:** May need vocabulary limits and scheduled-only mode
- **>30k items:** Requires performance tuning, possible architecture changes

## Configuration

All settings exposed via plugin configuration UI and stored in Jellyfin's plugin configuration system.

### Key Settings
- **Recommendation counts:** Movies and TV (default: 25 each)
- **Update schedule:** Daily at 4:00 AM by default (customizable via Scheduled Tasks UI)
- **Weighting factors:** Favorite boost (2x), recent watch emphasis (decay² amplification, default 1.0), recency decay half-life (365 days)
- **Performance tuning:** Vocabulary limits for actors, directors, and tags
- **Cold-start threshold:** Minimum watched items for personalization (default: 3)
- **Series filtering:** Exclude abandoned series from recommendations (configurable threshold)
- **Rating proximity:** Enable/disable rating-based scoring and adjust blending weight (default: enabled, weight 0.2)
- **Minimum rating / rating weight:** titles below 5.0 are not recommended, well rated titles move up (weight 0.15)
- Values outside their range are limited when the settings are loaded and saved (`PluginConfiguration.Normalize`)

## Testing Strategy

### Unit Tests
- Pure utility classes: 100% coverage (vector math, TF-IDF computation, weight calculations)
- Domain services: >80% coverage (embedding, user profiles, recommendation engine)
- Test fixtures for realistic scenarios (sci-fi fan, diverse tastes, new user)

### Integration Tests
- Live server tests validating end-to-end pipelines
- Refresh task end to end with mocked Jellyfin services (failure of one user, disabled users)

### Performance Tests
- Benchmark task included in plugin
- Measures all critical paths (vocabulary, embeddings, scoring)
- Validates against performance targets
- Reports to admin via UI

## Known Limitations

- **Rows need a host:** the rows appear through the Home Screen Sections plugin, the Quallenkino start page of the web module or the TV apps (`GET /LocalRecs/Recommendations`). Without any of them nothing is shown.
- **Nightly computation:** recommendations are computed by the scheduled task. In between, watched and started titles (and series with a newly watched episode) drop out at request time and the stored reserve moves up; new taste is only reflected after the next run.
- **No vote counts:** Jellyfin stores a community rating per item but not the number of votes, so a title with a high rating from few votes cannot be told apart from a well established one.
- **Year in review:** Jellyfin keeps only the date of the last play; exact numbers exist from the day the play journal started (see `docs/kinojahr.md`).

## Security & Privacy

**Privacy guarantees:**
- All computation happens on local server
- Watch history, searches and recommendations never leave the server. Optional outside requests (similar titles from TMDB/Trakt, Sonarr/Radarr, logos) send title IDs only; personal Trakt recommendations only after the user switched them on
- No tracking or telemetry
- User data isolated per Jellyfin's permission model

**Security considerations:**
- Private data endpoints always answer for the user of the token (`RequestUser.ResolveSelf`)
- Stores are guarded by locks and written atomically (temp file, then replace)
- Proper error handling to prevent information leakage in logs
- Respects Jellyfin's user permission model

## Summary

Local Recommendations provides a privacy-conscious, efficient recommendation system for Jellyfin that works within the constraints of the Jellyfin plugin API. By using content-based filtering (TF-IDF + cosine similarity) and rows that show the real library items (item IDs stored per user), the plugin delivers personalized recommendations accessible from any Jellyfin client while keeping all personal data on the server.

The architecture is designed for maintainability, testability, and performance on typical home server hardware, with clear extension points for future enhancements.
