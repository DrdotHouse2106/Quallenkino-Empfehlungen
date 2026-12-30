# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- World list and profile image catalog: default addresses now use the current repository name Quallenkino-Welten instead of relying on GitHub's redirect. Settings with the old default are switched automatically, own addresses stay.

## [12.66.4] - 2026-12-29

### Fixed

- Banner: a series no longer appears as „Weiterschauen“ or „Neue Folgen“ when its last episode is watched and only an earlier episode was skipped. New episodes after the last watched one bring it back.

## [12.66.3] - 2026-12-27

### Fixed

- Missing titles in worlds: ended or cancelled series showed „Serie seit 2015“ as if they were still running. They now show the years, e.g. „Serie 2015–2018“; „seit“ is only used for running series.

## [12.66.2] - 2026-12-24

### Fixed

- Jellyfin Web and the iOS/Android apps: titles can be removed from „Weiterschauen“ again. The plugin's own start page has no Jellyfin action sheet, so a long press (phone, 600 ms, scrolling cancels) or right click (desktop) on a card now opens a small dialog „… aus „Weiterschauen“ entfernen?“. The title is hidden through Jellyfin Enhanced (same endpoint as its own menu entry, progress is kept); without Enhanced an error is shown and nothing is changed. Own dialog instead of `window.confirm`, which app web views may not show.
- Quallenkino player: the fullscreen button could be missing in the browser, and double click did nothing. It depended on Jellyfin's own hidden button, looked up in the first player page in the DOM, which may be an old one (Jellyfin keeps up to three pages). In the browser the button now only depends on whether the browser allows fullscreen and calls Jellyfin's player directly; all other lookups use the visible page. The icon changes while in fullscreen.
- Quallenkino player with the pause screen of Jellyfin Enhanced: no second back button, close button and progress bar any more; the large buttons in the middle no longer cover logo and description (windows wider than 700 px, the bottom bar has the same buttons).
- Profile menu: „Quick Connect“ was sometimes under „Mehr …“ and sometimes shown directly. Jellyfin adds the entry after a server request, possibly after the menu was tidied; the menu is now rebuilt then. „Mehr …“ also folds a single entry.

## [12.66.1] - 2026-12-12

### Fixed

- „Dein Kinojahr“: titles marked as watched by hand no longer count. Jellyfin sets the date of the last play to the time of marking, so whole libraries marked at once ended up in the review. In the approximation from „last played“ (not the journal), titles of a minute in which more than 3 titles were marked are left out; their number is in the new field `markedByHand` and the footnote says „{n} Titel nicht gezählt, weil von Hand als gesehen markiert.“

## [12.66.0] - 2026-12-09

### Added

- „Dein Kinojahr“ (year in review per profile): `GET /LocalRecs/YearInReview?year=2026` returns hours, movies, episodes, series, top genres, top titles, top actors, busiest month, longest streak and first title of the year for the signed-in user (always the user of the token; only titles the profile may see). Field names are fixed lower case (`year`, `available`, `hours`, …), fields without a value are left out, `available: false` with fewer than 5 watched movies and episodes. `/LocalRecs/Web/Config` reports `"YearInReview": true`. Interface, accuracy and the layout for all clients: `docs/kinojahr.md`.
- Jellyfin Web (and the iOS/Android apps): page „Dein Kinojahr“ built from the existing blocks (tiles, Top 10 style row, chips), reachable in the profile menu under „Quallenkino“ and, from December 1 to January 31, as a hint on the start page after „Weiterschauen“ and „Als Nächstes“. „Was Quallenkino sich merkt“ shows how many plays are in the journal.
- Play journal (`plugins/LocalRecs/abspiel-journal.json`): from this version on the plugin writes down every play of a movie or episode (start, seconds actually played without pauses, finished or not), because Jellyfin only keeps the date of the last play. Until the journal covers a year the review uses that date as an approximation (every title once with its full runtime, in the year it was last watched) and says so (`basis`: `lastPlayed`, `mixed` or `journal`, `journalSince`). The journal follows the existing switches: only with behaviour signals on and not for users who switched noting off; switching off or „Alles löschen“ deletes it. Entries are kept for about three years.

### Changed

- Nightly refresh, performance: watched episodes of all series are asked for in one query per user (`GetPlayedAndTotalCountBatch`) instead of one query per series (candidates and taste profile; the date of the last watched episode is only looked up for series that have one), and the people of all titles are loaded in batches of 500 (`GetPeopleByItems`) instead of one query per title. Results are the same; where the server cannot answer in batches the old single queries are used.

- Variety: the limit „at most a third of a row from one genre“ now looks at all genres of a title, not only the first one. The first genre counts fully, every further genre half. Rows with single-genre titles stay as they were; a row is still filled up with the best remaining titles.
- Freshness of the rows between two runs: series of which an episode has been watched since the last run leave „Empfohlene Serien“ right away (one query for the whole row), and the run stores a small reserve behind each row (a quarter of the row, at least 3 titles) that moves up when titles are watched or started. Only the row itself counts as „recommended“ in the evaluation.
- Nightly refresh: disabled users are no longer computed. Their last stored recommendations stay, so the rows are there again right after re-enabling.
- `DESIGN.md` brought up to date (the sections on virtual libraries and play status sync, gone since 12.2.0, are removed). `dotnet-helper.sh` (a wrapper with a fixed Windows path) is removed; README and CONTRIBUTING use plain `dotnet` commands.
- CI (`tests.yml`): the web module is checked for syntax (`node --check`) and real errors (ESLint with a small configuration, `eslint.config.mjs`: unknown names, duplicate keys, unreachable code – no style rules). A second job builds and tests against the newest Jellyfin packages; it may fail without turning the run red and only reports. `release.yml` takes `targetAbi` from the `Jellyfin.Controller` version the plugin is built against instead of copying it from the previous manifest entry.
- Rating proximity: only titles rated worse than the user's own average lose points. Before, a title rated better than the average was punished just as much as a worse one.
- Cold start (popular titles for profiles with little history): started movies and series with watched episodes are no longer suggested (they are in „Weiterschauen“ / „Als Nächstes“).

### Fixed

- Nightly refresh: an error while computing one user no longer empties that user's rows. Before, a failed profile was replaced by the cold start (popular titles) and a failed computation by empty lists, both stored over the last good state. Now the user keeps the previously stored recommendations (also across restarts) and the run logs the warning `No recommendations generated for … users` with the user names.
- Cold start: the minimum rating now comes from the configuration the run was started with instead of the global plugin instance (same value in normal operation; without a plugin instance the filter was skipped).
- Settings: `Validate()` was never called. Invalid values in the settings file (edited by hand, restored, damaged) are now limited to safe ones when the settings are loaded and before they are saved (`Normalize()`): negative counts and boosts become 0, weights stay within 0–1, the minimum rating within 0–10, and a recency half-life of 0, below 0 or „not a number“ becomes the default of 365 days instead of making every profile fail.

## [12.65.0] - 2026-11-18

### Security

- Profile icons (E-1): icons with a `url` are only loaded via https from the logo hosts and the hosts of https catalogs, never from local or private addresses (checked after DNS resolution) and without redirects – like world logos. Served with `nosniff` and a sandbox CSP.
- Releases (E-2): the plugin package is now built, tested and published by GitHub Actions (workflow „Release“, GitHub release with ZIP, `manifest.json` updated automatically) instead of being built by hand and committed to `release/`.

## [12.64.0] - 2026-11-18

### Added

- Web module: „Alle Titel durchstöbern“ at the bottom of the home page (same as in the TV apps): all movies and series as banner cards, the large info area at the top shows the title under the mouse or focus and stays in place while scrolling. Filter movies/series, sort A–Z, recently added, release year or rating; more titles load while scrolling.

## [12.63.0] - 2026-11-17

### Added

- Problem reports from the apps: `POST /LocalRecs/ProblemReports` (signed-in user) with device, reason, playback method, tracks, detected audio output, player error and the last log lines. The title is taken from the server (only visible items), access keys are removed, at most 100 log lines and 10 reports per user and hour. Stored only on the server (`problemberichte.json`); new tab „Problemberichte“ and admin API (`GET`, `POST /{id}` with status/note, `DELETE /{id}`). Handled reports are removed after 90 days, at most 500 are kept.

## [12.62.1] - 2026-11-17

### Fixed

- Movies started and stopped right away were still recommended as the next part of a film series (`Nächster Teil nach …`); the next-part path now honours the pause too and does not skip to a later part.
- `feedback.json`: existing entries are tidied up on every refresh – references filled in, duplicates and entries under no longer existing item IDs merged into the current item (only if exactly one current title of that name exists for the user).

### Changed

- From three starts without progress a movie is held back regardless of when it was last started; repeated starts are logged at information level.

## [12.62.0] - 2026-11-16

### Added

- Rotation: a title that stood in the row for `IgnoredRecommendationDays` (14) without being watched is held back for `IgnoredRecommendationPauseDays` (new, default 35, 0 = off).
- Movies that were started but stopped right away (play count, no saved position, not played – Jellyfin keeps no position below 5 %) are not recommended for `AbortedStartPauseDays` (new, default 28, 0 = off). They count neither as interest nor as dislike; repeated starts are logged as a likely technical problem.
- Evaluation (`feedback.json`): entries keep a stable reference (TMDB ID, else IMDb ID, else title and year). After a new item ID (file replaced or converted and re-scanned) the history and hits continue under the new ID; legacy entries without reference are matched by title and duplicates merged.

### Changed

- Reason „Weil du „…“ geschaut hast“: the same watched title at most three times per row, then the next most similar one.

### Security

- Movie series images (`/LocalRecs/MovieSeries/{id}/Images/…`): type detected from the bytes (PNG, JPEG, WebP, GIF; also for cached images), size limit while reading, response with `X-Content-Type-Options: nosniff` and a sandbox CSP – like world logos and Radarr posters.

## [12.61.1] - 2026-11-05

### Fixed

- Personal order of missing world titles: search terms only count as whole words or title start (at least 4 letters; of typing states only the longest; German title more than original title) – „clev“ no longer matches „clever“, „sword“ no longer „Merlin und Mim“. The genre reason only names the first two (main) genres. Unreleased titles without a series or search relation come after released ones with relation; release dates more than a year ahead are clearly lowered.

## [12.61.0] - 2026-11-05

### Added

- Worlds in sections (like the brand tiles on Disney+): sections from the world list (`abschnitte`, e.g. Disney: animation, live-action remakes, adventure & fantasy, family; Marvel: MCU, X-Men, Spider-Man (Sony); DC; horror by film series). `GET /LocalRecs/Worlds/{id}/Sections` returns them in display order with the visible library titles and the missing titles of each section; `HasSections` in `/LocalRecs/Worlds`. Web module: „Nach Abschnitten“ is the first sort option for such worlds. The chronology is unchanged.
- Missing titles ordered per user: genres of watched titles (favourites and likes count more), watched parts of the same film series, recent searches, TMDB rating and popularity, newer titles slightly first. New fields `MatchScore`, `Reason`, `Section`, `Minor`, `VoteAverage`, `CollectionId`, `CollectionName`. Little-known titles in sections with a vote threshold are `Minor` (web: under „Alle anzeigen“).

### Fixed

- Web module: long lists of world titles are loaded in chunks (very large worlds could exceed the URL length).

## [12.60.1] - 2026-11-04

### Changed

- Missing titles of worlds (`/LocalRecs/Worlds/{id}/Missing`): no placeholders („Untitled X-Men Film“), no titles without date or year, no short films (movies under 40 minutes) – so Disney and Pixar do not list endless shorts.

## [12.60.0] - 2026-11-04

### Added

- Worlds: titles of the world list that are in no library. `GET /LocalRecs/Worlds/{id}/Missing` returns them with the same fields as the discover rows (German title, line incl. cinema note, FSK, genres, providers, German trailer incl. KinoCheck) plus `ChronologyIndex`, and the chronology with present and missing entries (`Index`, `Missing: true`, `TmdbId`, `MediaType`). Parental rating respected; TMDB data cached 24 hours per title. Setting „Welten: fehlende Titel zeigen“ (default on).
- Web module: missing titles dimmed with „Fehlt“ on the world page (below the titles, and at their place in the chronology), „x Titel · y fehlen“; a click opens the discover view (Jellyseerr state, „Anfragen“, trailer). Only when Jellyseerr is usable via Jellyfin Enhanced.

## [12.59.0] - 2026-11-04

### Security

- World logos: only from `image.tmdb.org`, `assets.fanart.tv`, `raw.githubusercontent.com` and the host of the configured world list; addresses resolving to loopback/private/link-local networks are refused (SSRF); no redirects; only PNG, JPEG, WebP or GIF detected from the bytes (SVG refused, also for cached and local logos). Served with `X-Content-Type-Options: nosniff` and `Content-Security-Policy: default-src 'none'; sandbox`.
- Radarr posters: no redirects for Radarr/Sonarr requests (the `X-Api-Key` header never follows a redirect), at most 10 MB, only raster images detected from the bytes, one shared fetch per image, same response headers.
- Private data only for the token's own user: behaviour (`Search`, `View`, `Me`), reminders and calendar link, „Später ansehen“ and „Weniger davon“ ignore `userId`, also for administrators; server API keys get nothing there.
- „Weniger davon“: titles and genres at most 80 characters, at most 300 shows and 50 genres per user (oldest dropped); `ProgramId`/`SeriesId` only resolve live TV programs (with live TV permission) and series visible to the user.

## [12.58.2] - 2026-11-02

### Fixed

- Movie series: if a later part was watched but an earlier one not (e.g. only part 3 of Minions), the card said „Weiter mit Teil 1“. It now says „Teil 1 fehlt noch“ (web dialog: „Teil 1 nachholen“). New field `NextIsGap` in `/LocalRecs/MovieSeries` and `/LocalRecs/MovieSeries/{id}`; the detail also has `Reason` now.

## [12.58.1] - 2026-11-02

### Fixed

- `DELETE /LocalRecs/LiveTv/Feedback?key=…` (the `Key` from the list, used by the TV app for „rückgängig“) answered 400; it now removes the show or genre mark with that key.

## [12.58.0] - 2026-11-01

### Added

- „Weniger davon“ for „Heute im TV für dich“, per user: show less often (score × 0.3, no longer a regular show), never (hidden, all episodes of the series) or genre less often (× 0.6). Effective on the next request (the recommendation cache of the user is dropped), undoable. API `GET`/`POST`/`DELETE /LocalRecs/LiveTv/Feedback`; stored in `livetv-weniger.json`, written under the lock. Administrators may only read with `userId`.
- Web module: „Weniger davon“ in the detail window and preview card of live TV programs (seltener / Genre seltener / nie mehr) with „Rückgängig“.

## [12.57.2] - 2026-11-01

### Fixed

- Trailer language: „OmU“ only with recognisable German subtitles („OmU“, „German Sub“, „deutsche Untertitel“), also in KinoCheck titles („… German Deutsch OmU“ was „de“). Foreign subtitles or original version („[ENG SUB]“, „English Subtitles“, „[Subtitled]“ without German, „OV“) count as foreign („en“). KinoCheck: German dubbed before OmU; replaces the TMDB trailer only if better.
- Web module: YouTube captions only for foreign trailers (`cc_load_policy=1&cc_lang_pref=de`); none for German audio or OmU (`cc_load_policy=0`).

## [12.57.1] - 2026-11-01

### Changed

- Web module, Discover: „Trailer ansehen“ plays the YouTube trailer embedded in fullscreen with autoplay (youtube-nocookie.com) instead of opening a new tab. Esc/back or leaving fullscreen closes the player and returns to the dialog; on iPhone the player fills the window and YouTube switches to fullscreen when playing.

## [12.57.0] - 2026-11-01

### Added

- Discover: German trailers from KinoCheck (`api.kinocheck.de`, TMDB ID only) when TMDB has none in German; trailer before teaser; answers cached 24 hours. Setting „Entdecken: deutsche Trailer von KinoCheck“ (on by default).
- New fields `TrailerLanguage` („de“, „OmU“, else e.g. „en“) and `TrailerSource` („tmdb“/„kinocheck“) in `/LocalRecs/Discover`. Web module: „Trailer ansehen (EN)“/„(OmU)“ for non-German trailers.

### Changed

- TMDB trailers: German also recognised by name („deutsch“, „german“); subtitled („[Subtitled]“, „OmU“) ranks after German dubbed and before English.

## [12.56.0] - 2026-11-01

### Added

- Web module, Discover rows („Demnächst im Kino“, „Neu dieses Jahr“): the view of a title not in the library shows its Jellyseerr state („Schon angefragt“, „Teilweise vorhanden“, „Schon vorhanden“) or a „Anfragen“ button (series: „Serie anfragen“ / „Fehlende Staffeln anfragen“), via Jellyfin Enhanced like the TV apps. Upcoming cinema releases can be requested too, with the note „Kommt nach dem Kinostart, sobald er digital verfügbar ist“. Only on button press; no button without Jellyfin Enhanced or a linked Jellyseerr user.

## [12.55.2] - 2026-10-29

### Fixed

- Web module: right after opening the app, the start page shows the rows of the last visit until fresh ones arrive. Tapping a started episode in „Weiterschauen“ (or „Als Nächstes“) could start yesterday's episode that has been watched since. Episodes are now checked fresh before playing: if watched, the next episode of the series plays; if everything is watched, the detail page opens.
- Play on a series without „Als Nächstes“ no longer starts the first (already watched) episode; it only starts episode 1 of a series never watched, otherwise the detail page opens.

## [12.55.1] - 2026-10-29

### Fixed

- Web module: if the login page or „Wer schaut?“ stayed open longer than 2 minutes, the start page, settings and user switch never started until a reload. It now keeps waiting (every second after 2 minutes) and also checks on every page change.
- „Demnächst“ movies: a cinema start from yesterday was shown as „heute“ and pushed the later digital release aside. The window now starts today; past days read „gestern“ or the date.
- Data files (behaviour, banner, „Später ansehen“, Trakt settings, live TV, feedback) are written one at a time, so an older state can no longer overwrite a newer one.
- Discover: if a TMDB answer was missing (except deleted titles), the rows are reloaded after 15 minutes instead of keeping the gap for 6 hours.

### Changed

- Administrators can use `?userId=` only for reading (GET); write requests always apply to their own profile. Server API keys are unchanged.

## [12.55.0] - 2026-10-27

### Added

- Worlds with an in-universe order (field `chronologie` in the world list, first for Star Trek): `/LocalRecs/Worlds` has the new field `Chronology` – sections `{ "Section": "…" }` and titles `{ "ItemId", "Label", "Seasons" }` (`Seasons` absent = whole series; the same series may appear several times with different seasons). Only titles the user can see; sections without a following title are left out; `null` without a list.
- `GET /LocalRecs/Worlds/{id}/Items?sort=chrono`: titles by their first position in the chronology, the rest by year.
- Web module: sort option „Chronologisch (Handlungszeit)“ on the world page (only for worlds with a chronology) with section headings and time/seasons below each card. Default stays „Neueste zuerst“.

## [12.54.3] - 2026-10-25

### Changed

- Discover providers in German spelling and without duplicates: „Paramount Plus“ and „Paramount+“ → „Paramount+“, „Disney Plus“ → „Disney+“ (generally „… Plus“ → „…+“), „Anime Digital Network“ → „ADN“, „Crunchyroll Premium“/„… Amazon Channel“ → „Crunchyroll“; at most 3 providers per title.
- Movies shown in „Demnächst im Kino“ are no longer repeated in „Neu dieses Jahr – Filme“.

## [12.54.2] - 2026-10-25

### Changed

- Discover „Neu dieses Jahr“ (movies and series): only titles in Latin script with a German translation (overview or own German title); released titles need at least 25 (movies) / 10 (series) votes at TMDB, upcoming ones a minimum popularity – niche and direct-to-video titles drop out. Order: popularity weighted by how close the date is to today (no longer purely by date). More candidates are looked at (45 instead of 30) to fill the rows. „Demnächst im Kino“ also only shows translated titles in Latin script.
- Streaming providers merged under their main name („Amazon Prime Video with Ads“ → „Amazon Prime Video“, „HBO Max Amazon Channel“ → „HBO Max“).
- New field `VoteCount`. `OfficialRating` stays absent when TMDB has no German rating (checked).

## [12.54.1] - 2026-10-25

### Fixed

- `/LocalRecs/*` with a server API key (no user in the token) threw „Guid can't be empty“ (HTTP 400/500) on almost every endpoint. Now:
  - With an API key, the parameter `userId` names the user (also for administrators' tokens); the answer is the same as for that user's own token.
  - Without user and `userId`: 400 with a hint instead of an exception.
  - Normal users cannot use `userId` to see other users' data – their own profile always counts.

## [12.54.0] - 2026-10-25

### Added

- **Discover rows from TMDB** for web and apps: „Demnächst im Kino“ (German cinema starts within 8 weeks), „Neu dieses Jahr – Filme“ and „Neu dieses Jahr – Serien“ (with German streaming providers). German titles and texts, genres, age rating, runtime, trailer (German preferred), date line per card; titles already in the library are marked and open the local detail page. Parental ratings respected, read only, cached 6 hours. API `GET /LocalRecs/Discover`, flag `Discover` in `/LocalRecs/Web/Config`, setting „Entdecken“ in the „Startseite“ tab.

### Fixed

- Style issue in the code of 12.53.0 that would have broken the next build (no change in behaviour).

## [12.53.0] - 2026-10-25

### Changed

- **Search-based suggestions only from real searches** (e.g. the hero showed „Weil du nach „The“ gesucht hast“ on Deadpool):
  - Stop words (the, der, die, das, a, an, und, of …) and terms without a word of at least 3 characters are ignored.
  - Only completed searches count: a found title was opened (detail page) or played within 30 minutes. Typing steps („Dea“ → „Deadp“ → „Deadpool“) replace each other; uncompleted searches are dropped after an hour and are no longer listed under „Was Quallenkino sich merkt“.
  - Titles found by name only count if the name really contains the term; the reason „Weil du nach … gesucht hast“ is shown only on the found title itself, not on similar titles (and never overwrites another reason with an empty one).
  - Searches noted before 12.53.0 count as not completed and no longer show up as reasons.
  - Server-side for all apps; no app change needed.

## [12.52.2] - 2026-10-24

### Fixed

- `/LocalRecs/Moments`: the anniversary row with titles of different years was titled „Heute vor X Jahren“ (the settings label); it is now „An diesem Tag erschienen“ (one year: „Heute vor 25 Jahren“). The web showed the same.
- Times of upcoming episodes across the change from summer to winter time: the offset of the request (e.g. +120 on 24 October) was used for dates after the change. Now the app's time zone is used: new optional parameter `timeZone` (IANA, e.g. `Europe/Berlin`, the web sends it); without it an offset of +60/+120 counts as German time.

### Added

- `/LocalRecs/Upcoming`: `LocalTime` („15:30 Uhr MEZ“) and `NextAfter` { `SeasonNumber`, `EpisodeNumber`, `EpisodeTitle`, `Date`, `LocalDate`, `Text` („Danach: S03E06 am So. 01.11.“) } for episodes; the web shows „Danach: …“ instead of „Danach folgen noch n weitere …“.
- `/LocalRecs/Upcoming/Series/{id}`: `Next.LocalTime`; the line names the zone („21:00 Uhr MEZ“).

## [12.52.1] - 2026-10-23

### Fixed

- Jellyfin Web: after signing out and in as another user in the same tab (without reloading), the home page kept loading forever. The user switch rebuilt the home page, but its load was skipped because the previous user's load was still marked as running, and that load belonged to the discarded page. A load now belongs to its page; after a switch the new page loads at once (a load hanging for more than a minute no longer blocks either). On a switch, live TV access, the libraries in the header, reasons and marked new episodes of the previous user are discarded, and the diagnostics log a new „Start Quallenkino“.

## [12.52.0] - 2026-10-23

### Added

- **Upcoming episodes on the series page:** below the facts the next episode Sonarr knows, without time limit („Neue Folge heute · 21:00 Uhr · Paramount+ · S02E05 Title“, „Staffelstart morgen“, „Nächste Folge am Fr. 31.10.“, „+2 weitere bis 06.11.“), and „Neu: S02E05“ for episodes that aired today and are already imported; those are marked NEU in the episode list. Uses Sonarr's series list (cached 6 h) and the series' episodes (30 min); same rights as „Demnächst“, read only.
- API `GET /LocalRecs/Upcoming/Series/{seriesId}` (204 without data).

## [12.51.0] - 2026-10-23

### Fixed

- API: every answer with a list of titles now carries `TotalRecordCount`, so clients that read it as a Jellyfin query result (e.g. `BaseItemDtoQueryResult` of the Jellyfin SDK, which requires the field) no longer fail silently: `/LocalRecs/Moments` (answer and each row), `/LocalRecs/MovieSeries/{id}` and `/ByItem/{itemId}` (parts), the recent world in `/LocalRecs/Worlds`. `/LocalRecs/Seasonal`, `/LocalRecs/MovieSeries`, `/LocalRecs/Upcoming` and `/LocalRecs/Billboard` always had it (also 0 when empty).

## [12.50.0] - 2026-10-23

### Fixed

- Banner on phones: the portrait card showed the poster with the logo laid over it, so the title appeared twice (most posters carry the title). It now shows the backdrop cropped to portrait with the logo or title; only without a backdrop the poster, then without logo or title.

## [12.49.0] - 2026-10-23

### Changed

- **„Demnächst“ names the date:** every card shows what comes when – „Neue Folge am Fr. 24.10.“, „Staffelstart …“ (E01 of season 2+), „Serienstart …“ (S01E01), „Kinostart am …“, „Digital ab …“, „Auf Disc ab …“, with „heute“/„morgen“. Cinema releases (Radarr `inCinemas`) are included; the earliest date in the period counts. Landscape cards also on phones (also for the time-based rows, so their reason line shows).
- A click shows the upcoming episode (SxxEyy, title, day, time, network, overview, further new episodes) with „Zur Serie“, or the movie with its date, instead of just opening the series.
- Sorted by date, the next first; on the same day favourite and recently watched series first.
- API `GET /LocalRecs/Upcoming`: new fields `ReleaseType` (`NewEpisode`, `SeasonPremiere`, `SeriesPremiere`, `Cinema`, `Digital`, `Physical`), `LocalDate`, `Network`, `EpisodeOverview`; `Subtitle` is the card text.

## [12.48.0] - 2026-10-23

### Added

- **„Demnächst“** from Sonarr and Radarr (read only): next new episode per series in the user's libraries (14 days), monitored movies with a digital or disc release (30 days); favourites and recently watched series first; library access (movies by Radarr root folder name) and parental rating per user. Settings for addresses, API keys (header only, never logged, removed from config backups), periods and a connection check. API `GET /LocalRecs/Upcoming`, `/Upcoming/Movies/{id}/Images/Poster|Backdrop`, `/Upcoming/Status`; `Upcoming` in `/LocalRecs/Web/Config`.
- `/LocalRecs/Web/Config`: `MoviesTitle`, `SeriesTitle`, `LiveTvTitle`, `LiveTvRow` – the row titles and the live TV switch now apply to the Quallenkino home.

### Changed

- **Home Screen Sections is no longer needed:** the sections are no longer registered (no reflection, no section ID migration, no retries at start-up); the start-up service only cleans up and queues the first calculation. The settings page checks File Transformation instead. Home Screen Sections can be uninstalled.
- „Klassische Startseite anzeigen“ is now „Jellyfin-Startseite anzeigen“ (Jellyfin's own home page).
- Jellyfin Web: the sidebar group „Jellyfin Enhanced“ („Enhanced Panel“) is hidden; the panel stays in the profile menu.

### Removed

- Home Screen Sections sections `LocalRecsMovies`, `LocalRecsShows`, `LocalRecsLiveTv`, `LocalRecsMovieSeries`, `LocalRecsSeasonal` and the time-based sections of 12.46.0.

## [12.47.0] - 2026-10-23

### Changed

- **Tidier profile menu** in Jellyfin Web: directly visible only „Profil wechseln“, „Zufälliger Titel“ and tucked buttons of other plugins; Quallenkino functions (profile image, Trakt, „Was Quallenkino sich merkt“, calendar, player switch, „Diagnose senden“ only with diagnostics on) under the expandable entry „Quallenkino“; SyncPlay, cast and Quick Connect under „Mehr …“ (Jellyfin's own entries are only hidden and triggered, behaviour unchanged). The list of other saved profiles at the top is gone – „Profil wechseln“ opens „Wer schaut?“.

### Fixed

- Profile menu: „Abmelden“ was centred without icon and „Diagnose senden“ was appended below it; „Abmelden“ is now a normal entry with icon at the bottom, „Diagnose senden“ sits in the „Quallenkino“ group.

## [12.46.0] - 2026-10-22

### Added

- **Time-based rows** (`GET /LocalRecs/Moments?utcOffsetMinutes=&key=`, rows with `Key`, `Title`, `Items`, `Reasons`; Home Screen Sections one section per row; each switchable):
  - „Läuft heute im TV – hier ohne Werbung“ (`ontv`): library titles airing on live TV until 02:00, matched by IMDb/TMDB/TVDB or title (+ year for movies), only with live TV access.
  - „Neu diese Woche“ (`newthisweek`): new unwatched movies and series with new episodes, 7–30 days (default 14), by taste.
  - „Vor dem Kinostart: Hol die Reihe nach“ (`cinema`): a new part of a movie series in cinemas within 4 weeks → next unwatched part (or the last one to refresh). Parts and release dates in the server's metadata country looked up weekly at TMDB (`collection/{id}`, `movie/{id}/release_dates`, only IDs sent).
  - „Heute vor X Jahren“ (`anniversary`): released 10, 20, 25, 30 … years ago today, at most 6.
  - „Vor einem Jahr hast du …“ (`yearago`): watched 330–400 days ago, without thumbs down and without rewatches since.
- **Weekday and bedtime:** per profile learned share of long content on weekday vs. weekend evenings and the usual bedtime; from 19:00 titles that no longer fit move back in recommendation rows and the banner (`EnableWatchRhythm`, `WatchRhythmWeight` 0.3). Defaults until learned.
- **Time-of-day defaults:** family/animation in the daytime, horror/thriller at night while a daypart has too few plays.
- `/LocalRecs/Web/Config`: `Moments`.

### Changed

- „Passend zur Jahreszeit“: movies and series before episodes, first one episode per series; specials (season 0) only when the file name agrees.
- Web cards: portrait images (e.g. series posters for episodes without a landscape image) are shown whole in the landscape frame; episode images only when landscape.

## [12.45.0] - 2026-10-22

### Added

- **„Filmreihen für dich“:** own row for movie series (TMDB collections) with at least two parts in the user's libraries – started series with the next part first, then series that fit the taste, series forming a world last. Card with series backdrop, „x von y gesehen · Weiter mit Teil n“; a click shows all parts in release order; „Weitere Teile der Reihe“ in a movie's info view. Membership from the TMDB collection on the movie, Jellyfin collections with TMDB ID or a nightly TMDB lookup (`filmreihen.json`, only movie IDs are sent); series images cached on the server. Home Screen Sections section „Filmreihen für dich“. API `GET /LocalRecs/MovieSeries`, `/{id}`, `/ByItem/{itemId}`, `/{id}/Images/Poster|Backdrop`.
- **„Passend zur Jahreszeit“:** Christmas (first Sunday of Advent–26 Dec), New Year's Eve (27 Dec–1 Jan), Halloween (15–31 Oct), Easter (Good Friday–Easter Monday), optionally Valentine's Day. Detected by TMDB keywords (nightly, `jahreszeit-stichwoerter.json`), equal tags, whole words in titles and episodes/specials with such titles; libraries and parental ratings per user respected; from 4 titles. Home Screen Sections section „Passend zur Jahreszeit“. API `GET /LocalRecs/Seasonal`.
- `/LocalRecs/Web/Config`: `MovieSeries`, `MovieSeriesTitle`, `Seasonal`.

### Documentation

- README: new section „Häufige Probleme“ (README.en.md: „Troubleshooting“) with symptom, cause and fix for installation and updates, start page and banner, Jellyseerr results in the search, live TV and programme guide, Trakt and TMDB, the diagnostics switch and profiles.

## [12.44.0] - 2026-10-21

### Added

- **Diagnostics of the Jellyseerr section in the search, part 2:** when Jellyfin Enhanced's „Seerr“ section is inserted, moved or removed (with the calling code for `remove()`/`removeChild`), rebuilds of the search page and address changes (pushState/replaceState/hashchange) with the state of the search field and the section. The first round from the iOS app showed: Enhanced loads, the search answers with 200 and is rendered, but the section is gone afterwards – this round shows what removes it. Reproduced in vain with the iOS app's NativeShell script, mobile layout, slow Jellyfin search and existing results (programmes, episodes): there the section stays.

## [12.43.0] - 2026-10-21

### Added

- **Diagnostics for the Jellyseerr results of Jellyfin Enhanced in the search** (switch „Diagnose“): requests to `/JellyfinEnhanced/jellyseerr/…` (path, status, time – no search term), Enhanced's Seerr messages (quoted texts removed) and, after a typing pause, whether Enhanced is loaded and configured and whether its „Seerr“ section is visible with how many cards. Helps with results missing only in one app (e.g. the iOS app). Checked: the Quallenkino interface does not change the search page; with Enhanced 12.13 the Seerr results show on desktop and in phone layout.

## [12.42.0] - 2026-10-21

### Added

- **Banner mixes discovery with what fits right now:** about 40 % are started series with unwatched (also new) episodes and started movies, labelled „Weiterschauen“, „Neue Folgen“ or „Fortsetzen“ (`Reasons` in the answer); the rest comes from the best recommendations.
- **„Später“** on the banner: takes a title out of the banner for three weeks without touching the recommendations and without counting as rejection (`POST/GET /LocalRecs/Billboard/Later`, `DELETE /LocalRecs/Billboard/Later/{itemId}`); listed with „Wieder zeigen“ under „Was Quallenkino sich merkt“.
- Endpoint names for the TV apps: `GET /LocalRecs/Billboard?limit=&utcOffsetMinutes=` (alias of `/LocalRecs/Banner`), flag `"Billboard": true` in `/LocalRecs/Web/Config`.

### Changed

- Weekday evenings (Sunday to Thursday, 17–22) movies over 100 minutes count half in the banner.
- Titles shown in the banner on several of the last 7 days but never opened come up less often.
- The banner only contains titles with a backdrop; titles dropping out during the day (watched, „Später“) are replaced, the others stay.

## [12.41.0] - 2026-10-21

### Added

- **Banner of the day:** `GET /LocalRecs/Banner?count=5&utcOffsetMinutes=` picks movies and series for the big banner from the best 30 recommendations, weighted at random with date + user as seed – the same on all devices during a day, new every day. Titles from the banner of the last days and recommendations ignored in the rows for a long time come up less often. The Quallenkino start page for Jellyfin Web uses it (one of the five per opened tab); TV apps can use it instead of the first items of the rows.

## [12.40.0] - 2026-10-21

### Security

- `trakt-konten.json` (own Trakt sign-ins) is written with file mode 600.
- XMLTV guides (programme source and actor source) are read up to 250 MB unpacked – larger or inflated (gzip) files are rejected instead of filling memory or disk.
- Note at „Wer schaut?“: switching away from a sign-in that is not remembered logs it out, also in a second tab.

### Changed

- **TMDB/Trakt similarity lists:** up to 4 titles are looked up at once, with a minimum gap per source (TMDB 100 ms, Trakt 400 ms) instead of one request every 260 ms.
- **Calendar feed (.ics):** cached for 60 seconds per user, dropped at once when reminders change.
- **Update:** an update alone no longer recomputes all recommendations at startup; only missing or outdated (older than 24 h) data does.
- **Top 10:** the background recomputation stops on server shutdown.
- Batch loading of user data also falls back on `MissingMethodException` (older 12.x servers).

## [12.39.0] - 2026-10-21

### Security

- **„Wer schaut?“:** administrator sign-ins are never remembered in the browser; switching away from a sign-in that is not remembered logs it out; removing a profile under „Profile verwalten“ calls `POST /Sessions/Logout` with its token; an administrator profile stored by older versions is removed and logged out on the next click. Warning on the settings page.
- **Calendar links** no longer evaluate `X-Forwarded-Proto`/`X-Forwarded-Host` themselves (spoofable); they use the public address from the settings or the request as Jellyfin sees it (Jellyfin applies forwarded headers for its known proxies).
- **Identity proof:** `Proofs` always holds at least 4 entries in random order, so known and unknown devices get answers of the same form; the request budget only drops expired minutes instead of resetting all limits.

### Changed

- **Top 10:** no request blocks a thread while another one computes the ranking – an older ranking is delivered at once and recomputed in the background; the first computation is awaited asynchronously.
- **Worlds:** the per-user cache of accessible titles drops expired entries and holds at most 50 users.
- **Trakt:** polling a device login is cancelled on a new login, on disconnect and on server shutdown.
- **Recommendation refresh:** user data (played, position, likes) is loaded in batches of 500 per user instead of one query per title (profile, candidates, unwatched filter).
- GitHub Actions pinned to commit SHAs.

## [12.38.0] - 2026-10-21

### Added

- **Metadata check** (settings tab „Metadaten“): per library how many movies and series lack genres, TMDB/IMDb ID, tags, cast, director, year, rating, overview or image; list of titles with „zu wenig“ (genres or ID missing) or „wenig“ metadata, worst first; „Neu abrufen“ per title or for all shown (normal Jellyfin refresh, fills gaps only). API `GET /LocalRecs/Metadata/Check`, `POST /LocalRecs/Metadata/Refresh` (admins).
- Settings page opens a tab from the address (`#/configurationpage?name=Quallenkino&tab=epg`).

### Fixed

- Dashboard → Live TV: „LocalRecs EPG“ was shown as „Unknown“ and its link led to „Seite nicht gefunden“ (jellyfin-web only knows XMLTV and Schedules Direct). With the web module it now reads „LocalRecs EPG (Quallenkino)“ and opens the „Fernsehprogramm“ tab; the broken address redirects there too.

### Changed

- „Nie Film“ also contains „Reisen“ (travel). Existing settings get it once on update; removing it afterwards sticks.

## [12.37.0] - 2026-10-21

### Changed

- **Searches and opened titles are kept longer and count longer:** by default 365 days (before 30) and up to 1000 entries each (before 100); a third after 30 days (before 7). Adjustable in the settings: „Speicherdauer in Tagen“ (7–1095), „Einträge je Benutzer“ (50–5000), „Nachwirkung in Tagen“ (3–365).
- Repeated interest in the same title adds up (at most like a fresh search); the strongest 300 interests are used, cached until something changes.
- „Was Quallenkino sich merkt“ shows the number of entries, the storage time and „Alle anzeigen“.
- `GET /LocalRecs/Behavior/Me` also returns `RetentionDays` and `MaxEntries`.

## [12.36.0] - 2026-10-21

### Added

- **How far and how often:** rewatched movies count more (twice 1.25×, from four times 1.75×), started movies (at least a quarter, not abandoned) count as weak interest, series by the share of watched episodes (0.6×–1.4×, one batch query for all series).
- **Time of day:** per user a profile of what is watched in the morning, daytime, evening and night (play times of movies, episodes and live TV). The Quallenkino start page orders the rows movies/series/live TV by it, and titles with genres typical for the time of day move up a little. From 15 plays per daypart; time zone of the browser.
- **Searches and opened titles** count as short-term interest: similar titles move up for a few days with the reason „Weil du nach „…“ gesucht hast“ / „Weil du dir „…“ angesehen hast“. Kept on the server for 30 days (at most 100 entries each). Profile menu „Was Quallenkino sich merkt“ shows what is noted, switches it off (deleting everything) or deletes it. Admin switches and weights in the settings.
- Recommendations are sorted again when fetched (start page, Home Screen Sections, `GET /LocalRecs/Recommendations?utcOffsetMinutes=`), so searches take effect at once.
- API: `POST /LocalRecs/Behavior/Search`, `POST /LocalRecs/Behavior/View`, `GET /LocalRecs/Behavior/Daypart`, `GET/POST/DELETE /LocalRecs/Behavior/Me`.

## [12.35.0] - 2026-10-21

### Added

- **Identity proof for apps in the home network:** `GET /LocalRecs/Identity/Challenge?nonce=…` (header `X-Device-Id`) returns `Proof = HMAC-SHA256(SHA-256(access token), "nonce|ServerId|host")` for each access token of the device, so an app can check that its own server answers before it sends the token over http. Anonymous, but only for direct connections from the local network (no forwarding headers) – a fake server cannot relay the challenge to the real one over the internet, and the host the app connected to is part of the proof. 30 requests per minute and address.

## [12.34.0] - 2026-10-21

### Security

- **Worlds and Top 10 showed titles from libraries the user has no access to** (names, images, counts). Jellyfin's `BaseItem.IsVisible` only checks parental rating and tags, not library access; and library access is only applied to queries without item IDs. Worlds now use one query of everything the user may see (cached, renewed at once when the access changes); Top 10, home screen sections and film series use `IsVisibleStandalone`.
- **Personal Trakt recommendations only after the user switches them on** (default off). The Trakt plugin's `Trakt.xml` is only read after that.
- **Configuration backups contain no keys** (TMDB key, Trakt client secret, fanart.tv key); existing backups are cleaned at start. New admin API to list and restore backups (`GET /LocalRecs/Config/Backups`, `POST /LocalRecs/Config/Backups/{name}/Restore`); restoring keeps the current keys.
- The settings page shows which TMDB key is used (own, Jellyfin's setting, Jellyfin's built-in key); new switch to not use Jellyfin's key (`GET /LocalRecs/Similarity/Status`, admin).

### Changed

- **Faster start page:** worlds cache what a user may see for 15 minutes (one library query instead of one lookup per title) and the last watched titles for 5 minutes; the world membership is computed by one request only (single flight). Top 10 ranking is cached server-wide per type and period for 10 minutes.
- The TMDB/Trakt similarity lists are fetched after the recommendations are stored, so a long first fetch no longer delays them.

## [12.33.0] - 2026-10-20

### Added

- **Similar titles from TMDB and Trakt:** public similarity lists (TMDB "recommendations" and "similar" per title, optionally Trakt "related") are an extra signal. Library titles named as similar to watched or liked titles get a bonus („Gewicht der ähnlichen Titel“, default 0.25; doubled for users with little watch history) and the reason „Ähnlich wie „…““. Only title IDs are sent; the whole library is looked up bit by bit (watched titles first), so the requests reflect the library, not the watch history. Cache 7 days (`aehnliche-titel.json`), at most 400 titles per run, pause between requests, retry after HTTP 429, a rejected key stops that source for the run. Key: own TMDB key (v3 key or v4 read token) or the one of Jellyfin's TMDb plugin; Trakt needs an own Trakt app. Without key or on errors it is silently skipped.
- **Personal Trakt recommendations** for users with a Trakt account (`/recommendations/movies` and `/shows`, weight 0.5, reason „Für dich bei Trakt empfohlen“): own login in Quallenkino with a code (profile menu „Trakt-Empfehlungen“, needs client ID and secret of an own Trakt app) or – read only – the link of the Trakt plugin (`Trakt.xml`, never refreshed or written back). Each user can switch it off; only the recommendation list is fetched (every 12 hours), nothing is sent to Trakt. API: `GET/POST /LocalRecs/Trakt/Me`, `POST/DELETE /LocalRecs/Trakt/Me/Login`.
- Concept for voluntarily shared watch histories (not built): `docs/konzept-gemeinsame-empfehlungen.md`.

### Changed

- The IMDb ID is part of the item metadata (for Trakt).

## [12.32.0] - 2026-10-20

### Changed

- **The Quallenkino player is on again in the Jellyfin iOS app** (like in the browser and the Android app), now that it controls Jellyfin's player directly (12.31.1/12.31.2). Back to the classic player per device via ⋮ → „Klassischer Player“; the profile menu item „Quallenkino-Player testen“ is gone. If the app plays videos itself (setting „native video player“), the Quallenkino player stays off.
- World page: the filters „Alle | Filme | Serien“ are only shown if the world has both movies and series; otherwise only the sort order.

## [12.31.2] - 2026-10-20

### Fixed

- **Quallenkino player on iPhone (iOS app and Safari):** the full-screen key is hidden where the browser cannot show page elements in full screen (iPhone) – Jellyfin would move the video into iOS's native full-screen player, without the Quallenkino controls. In the iOS app the native full-screen player is left again right away if it opens anyway. The video gets `playsinline` and no native controls; it no longer takes taps (they belong to the Quallenkino controls), and the controls get their own layer above the video.

### Added

- Diagnostics: taps on the player surface are recorded as steps; opening of the native full-screen player is sent immediately.

## [12.31.1] - 2026-10-20

### Fixed

- **Quallenkino player in the Jellyfin iOS app:** play/pause, ±10 s, the progress bar, title and remaining time did not work, because they depended on the own session (not remote-controllable in the app) and on Jellyfin's hidden control bar. The player now controls Jellyfin's local player directly through the playback manager (position, seek, play/pause, audio and subtitle tracks, title of the playing item); session and hidden control bar remain as fallback.

### Added

- Diagnostics: every key press in the Quallenkino player is sent immediately, with whether Jellyfin's player was found, and errors of the action.

## [12.31.0] - 2026-10-20

### Changed

- **Playing starts directly in the browser/app** through Jellyfin Web's own playback manager (like Jellyfin's play buttons), at the saved position – no round trip via the server (PlayNow to the own session) and no detour via the detail page. Faster everywhere and works in the Jellyfin iOS app, whose session does not support remote control. Jellyfin Web does not expose the playback manager globally; it is looked up once among the loaded Webpack modules. Fallbacks stay: PlayNow via the own session, then Jellyfin's play button on the detail page.
- Quallenkino player: switching live TV channels also starts directly.

## [12.30.1] - 2026-10-20

### Fixed

- **Playback in the Jellyfin iOS app:** „Abspielen“ (hero, detail view, Continue Watching) only opened the detail page or did nothing when the own session could not be found or controlled. Playback now starts locally through Jellyfin's own play button of the detail page (resuming at the saved position) when no controllable session is found, when the PlayNow request fails, or when 6 s after PlayNow no playback has started (no player and no PlaybackInfo request).

### Added

- Diagnostics: the steps around playing (play request, own session found or not and why, PlayNow sent/accepted, fallback) are sent immediately, not only after a crash. Profile menu „Diagnose senden“ sends the last 30 steps on demand. Taps on cards and buttons are recorded as steps.

## [12.30.0] - 2026-10-20

### Added

- **Diagnostics** (setting „Diagnose: Fehler der Weboberfläche ins Serverlog schreiben“, default off): Jellyfin Web reports script errors, rejected promises and video errors to `POST /LocalRecs/ClientLog`. Steps (view, play request, player start/stop, video events, a heartbeat every 5 s, full-screen switches of the iOS app) are kept in the browser; if a page ended without `pagehide` (the WebView crashed), the next start sends the last 30 steps. Written to the server log as warnings „Quallenkino-Diagnose [user · client version · device]“; access keys are removed, at most 300 lines per user and minute.
- **iOS app:** „Quallenkino-Player testen“ in the profile menu switches the Quallenkino player on for this device only (back via ⋮ → „Klassischer Player“). If the app plays videos itself (setting „native video player“), the Quallenkino player stays off.

### Fixed

- Player: while loading only the loading circle is shown, no pause symbol inside it.

## [12.29.4] - 2026-10-20

### Fixed

- Episodes with date numbering (e.g. YouTube channels: season = year, episode = 101799) no longer show „S2026:F101799“: cards, preview, detail view and player show only the episode title (or the release date), the episode list leaves the number empty. Applies when the season number is above 1900 or the episode number above 9999.

## [12.29.3] - 2026-10-20

### Fixed

- Start page: tapping a started title (progress bar) in landscape cards (tablet, desktop) now resumes playback directly, like the portrait cards on phones. These cards also show the play symbol in the middle; the symbol never catches the tap itself.

## [12.29.2] - 2026-10-20

### Fixed

- **iOS app:** The Quallenkino player stays off in the Jellyfin iOS app for now (the app's WebView crashed and reloaded when playback started). The app's own player is used there; Safari, browsers and the Android app keep the Quallenkino player.
- Detail view on phones: long overviews (e.g. YouTube channels full of links) are clamped to 4 lines with „Mehr“/„Weniger“, long URLs wrap, and the episode list no longer runs off the right edge of the screen.

## [12.29.1] - 2026-10-20

### Fixed

- **Settings were reset to defaults** when two plugin versions were loaded at the same time (e.g. during a rename): Jellyfin writes a default configuration over the file as soon as it cannot read it. The plugin now refuses to write plain defaults over an existing, different file, reloads the file shortly after, and keeps a backup before every save (`plugins/configurations/Jellyfin.Plugin.LocalRecs.sicherungen/`, last 10).
- LocalRecs EPG: sports programmes no longer become series through their sub-title („UEFA Champions League: Highlights“).

### Added

- „Regeln testen“ shows the active rule lists (never movie, neither movie nor series, movie categories, minimum length, movie hints) – to check the saved settings.

## [12.29.0] - 2026-10-20

### Changed

- **Name in Jellyfin: „Quallenkino“** (catalog, plugin list, settings page, task category). „Quallenkinoplugin für Jellyfin“ remains the name outside Jellyfin (repository, README). New catalog image.
- **The Quallenkino player is on for everybody by default** (new switch „Quallenkino-Player für alle Benutzer“; off = only the selected users) – also in the Jellyfin apps for iOS and Android.

### Added

- **Clean-up of old plugin folders:** Jellyfin removes old versions only if the name stayed the same. On start the plugin now deletes older folders with the same plugin ID (e.g. „Local Recommendations_12.26.0.0“, „Quallenkinoplugin für Jellyfin_12.28.0.0“); its data folder is never touched. If an old version was loaded at the same time, restart Jellyfin once.
- LocalRecs EPG: rule „Nie Film“ (documentary, reportage, magazine categories – even with director and length) and „Weder Film noch Serie“ (teleshopping by category or channel: HSE, QVC, 1-2-3.tv, Juwelo …).
- „Regeln testen“ shows per example what the „XMLTV-Quelle für Darsteller“ knows (hit with director/year/IMDb or no hit with time window); the guide refresh logs once whether that source is loaded.
- `extras/epg-enrich`: MagentaTV version (merge with `--merge`/`EPG_MERGE_FILE`, MagentaTV Bundesliga titles) and `magentatv/` with `run.sh`, `merge.mjs`, actors patch and an example channel list.

### Fixed

- LocalRecs EPG: movie hints from the second source were skipped as soon as the programme had any `<url>`; now only an own director or IMDb link skips them.
- „Regeln testen“ with `path=` used the download cache of a previous test with another source (cache now per provider and source).

## [12.28.0] - 2026-10-20

### Changed

- **New name: „Quallenkinoplugin für Jellyfin“** (formerly „Local Recommendations“) – the plugin has grown far beyond recommendations. Plugin ID, DLL, settings, data folder and all APIs (`/LocalRecs/…`) stay the same, so an installed copy is simply updated. The credit to the original project (rdpharr/jellyfin-plugin-localrecs, GPL) stays.

## [12.27.0] - 2026-10-20

### Changed

- **LocalRecs EPG: movie hints from the second source.** Programmes and channel IDs still come from the programme source (e.g. m3u-editor, whose IDs match the tuner); director, year and IMDb are taken from the „XMLTV-Quelle für Darsteller“ when the programme itself has none (match by start ±15 min and title, channel IDs may differ). The first guide load after a start waits up to 2 minutes for that file. „Regeln testen“ shows how many programmes got hints.
- **The production year alone no longer makes a movie** (shows and teleshopping often have a `date`): new switch „Produktionsjahr allein“ (`EpgMovieByYear`, default off) replaces `EpgMovieByDate`.

## [12.26.1] - 2026-10-20

### Changed

- Wording: the start page, detail view and player of Jellyfin Web are now called „Quallenkino-Stil“ / „Quallenkino-Player“ in the settings, the web module, the README and the catalog texts (no more references to other streaming services).

## [12.26.0] - 2026-10-20

### Added

- **Own programme guide provider „LocalRecs EPG“** (replaces Jellyfin's built-in XMLTV provider, registered as listings provider `localrecs-epg`): reads XMLTV (URL or path, also `.gz`) and decides movie or series with switchable rule blocks instead of the „movie categories“ list – series by episode number (xmltv_ns or on-screen `S02E02`, „Staffel 2, Folge 2“, `2x02`), movie by length (default 75 min) plus director, `date`, IMDb link or movie category (never sports/news), series by sub-title, kids/news/sports by category or channel. Genres are kept; programme IDs, ShowId and SeriesId are built exactly like the built-in provider, so recordings and series timers survive the switch.
- Settings tab „Fernsehprogramm“: set up the provider (takes over source, tuners and channel mapping from the old provider, puts itself first, refreshes the guide), all rules, „Regeln testen“ (counts and examples with reasons) and „Fernsehprogramm neu laden“. API for admins: `GET /LocalRecs/Epg/Providers`, `POST /LocalRecs/Epg/Setup`, `POST /LocalRecs/Epg/Refresh`, `GET /LocalRecs/Epg/Test`.

### Changed

- Settings page completely in German (tabs „Einstellungen“ and „Aktionen“, all labels, help texts and buttons); scheduled tasks are now called „Empfehlungen aktualisieren“ and „Leistungstest der Empfehlungen“ (keys unchanged).
- The Quallenkino-style player is no longer marked as test.
- README (de/en) brought up to date: feature list, manual installation without fixed version numbers, tab names, detail view, profile menu, preview card bell, EPG provider.

## [12.25.1] - 2026-10-20

### Fixed

- Start page: the bell on tiles of upcoming programmes could not be clicked on PCs because the preview card covers it. The preview card now has its own bell (next to the record button, also for users without recording rights).

## [12.25.0] - 2026-10-20

### Added

- **Record from the Quallenkino-style views:** info view of a programme with „Aufnehmen“ and, for series, „Serie aufnehmen“ (status „Aufnahme geplant ✓“ / „Serie wird aufgenommen ✓“, a second click cancels after a confirmation); round record button on the start page preview card. Uses Jellyfin's defaults (`GET /LiveTv/Timers/Defaults?programId=`, then `POST /LiveTv/Timers` or `/LiveTv/SeriesTimers`), only for users allowed to manage recordings.

### Changed

- Programme info view: „Sender einschalten“ instead of „Alle Optionen“ – the old Jellyfin programme page is no longer needed.

## [12.24.0] - 2026-10-20

### Added

- **Reminder bell in Jellyfin's own live TV views:** bell on tiles of upcoming programmes in the „Programme“ tab, „An Sendung erinnern“ / „An Serie erinnern“ at the top of the context menu, „Merken“ / „Serie merken“ in the guide's programme dialog. All bells of a programme update together.

### Fixed

- Jellyfin's programme rows (series, movies, sports, kids, news) also listed programmes that were already airing with their start time from the morning: requests with `hasAired=false` now get `minStartDate=now` and are sorted by start (old and new live TV page).
- Start page preview card: „Weitere Infos“ on an airing programme started playback; it now opens the info view (only the play button plays). Upcoming programmes also open the info view with the bell instead of Jellyfin's detail page.

## [12.23.0] - 2026-10-20

### Changed

- **Profile menu in the Quallenkino style** (Jellyfin Web with the Quallenkino start page): black, slim rows with grey icons, underline on hover, „Abmelden“ set apart at the bottom. At the top the other saved profiles of „Wer schaut?“ with their image (one click switches) and „Profile verwalten“ (opens the picker in manage mode).

### Fixed

- **Calendar on iPhone:** the iPhone camera does not open webcal links from a QR code. The QR code now leads to a subscribe page (`/LocalRecs/Calendar/{token}/Abonnieren`, no sign-in) whose button opens the subscribe dialog in Safari; in the iOS app „Im Kalender abonnieren“ opens that page too. `GET /LocalRecs/Calendar` also returns `PageUrl`; `Calendar/Qr` defaults to `target=page`.
- An empty calendar feed contains an invisible all-day placeholder (2000-01-01), because iOS rejects subscriptions without events; `X-WR-TIMEZONE` was removed (all times are UTC anyway).
- Profile menu: Jellyfin Enhanced's random button showed a white square instead of the dice and wrapped – now „Zufälliger Titel“ with a dice icon.

## [12.22.0] - 2026-10-20

### Added

- **Profile images from figures and a background color**: the server renders a round 512×512 PNG and sets it as the Jellyfin profile image of the signed-in user (own image only, honours „change user preferences“). Jellyfin Web: „Profilbild wählen“ in the profile menu and in „Wer schaut?“ → „Profile verwalten“ (also for saved profiles before sign-in). API for apps: `GET /LocalRecs/Avatars`, `GET /LocalRecs/Avatars/Icons/{category}/{icon}`, `POST /LocalRecs/Avatars/Me`; `/LocalRecs/Web/Config` reports `Avatars` and `AvatarCatalogUrl`.
- Settings: on/off (default on), catalog URL (default: Jellyfin-Welten/icons, about 85 OpenMoji figures, CC BY-SA 4.0) and additional catalogs whose categories are added. Catalog and images are cached (6 h / 7 days), only PNG, JPEG and WebP are accepted.

### Changed

- „Wer schaut?“ → „Profile verwalten“: tapping a profile opens the image picker with „Aus diesem Browser entfernen“.
- No second „Wer schaut?“ after a reload in a tab that is already signed in.

## [12.21.0] - 2026-10-20

### Added

- **„Wer schaut?“ profile picker for Jellyfin Web** (setting „Wer schaut?“ – Profilauswahl, default off): avatars when the app opens (once per tab), switch with one click without PIN, „Profil hinzufügen“ signs in another person without signing out the others, „Profile verwalten“ removes a profile from this browser. Sign-ins stay in the browser's local storage; invalid ones (after „Abmelden“) are removed with a hint. Profile menu: „Profil wechseln“. `/LocalRecs/Web/Config` reports `ProfilesEnabled`.

## [12.20.0] - 2026-10-20

### Added

- **Live TV reminders with calendar subscription**: remember single programmes or whole series (all future broadcasts with the same title within 14 days, episodes with the same title only once). Per-user iCal feed with a secret token (`/LocalRecs/Calendar/{token}.ics`, no sign-in needed for calendar apps), alarm before the start (setting, default 10 min), events from 2 days ago onwards; link can be renewed (old link stops working). API for apps: `/LocalRecs/Reminders`, `/LocalRecs/Reminders/Series`, `/LocalRecs/Calendar`, `/LocalRecs/Calendar/Renew`, `/LocalRecs/Calendar/Qr` (QR code as SVG, own encoder without extra package). `/LocalRecs/Web/Config` reports `"Reminders": true`.
- Jellyfin Web: bell on upcoming live TV tiles, programme page in the Quallenkino style with „Merken“ / „Serie merken“ (and „Einschalten“ while airing), profile menu „Erinnerungen im Kalender“ with subscribe (webcal), copy link, QR code, renew link and the list of reminders.
- Settings: public address for calendar links, reminder minutes.

### Changed

- Quallenkino player: the audio & subtitles button shows a speech bubble with lines instead of „CC“.

### Fixed

- Jellyfin 12 expects `ApiKey` instead of `api_key` in links: hero trailers and the QR code use `ApiKey` now.

## [12.19.0] - 2026-10-20

### Added

- **Quallenkino-style player (test, opt-in per user)** for Jellyfin Web and the phone apps – new setting „Quallenkino-Player (Test) für diese Benutzer“. Own controls over the playback, Jellyfin keeps playing (no own player core):
  - top: back and title (series · S1:F5 title, live TV: channel and programme);
  - centre: big play/pause and ±10 s; bottom: wide progress bar with gradient, trickplay preview while dragging/hovering, remaining time;
  - right: next episode, episode list of the season, audio & subtitles in one menu, speed, fullscreen, ⋮ (quality & playback settings, chapters, picture-in-picture, AirPlay, recording, „Klassischer Player“);
  - volume on PCs only; controls hide after 3 s; keyboard keeps Jellyfin's keys (space, arrows, F, M); phones: tap shows/hides, double tap left/right = ±10 s;
  - seeking uses Jellyfin's position slider (correct with transcoding and live TV), audio/subtitle changes are sent to the own session like Jellyfin's remote control (fallback: Jellyfin's menus); live TV: no seeking, LIVE badge, channel up/down; music is not affected; safe areas for the iOS app;
  - skip countdown and Jellyfin's „Up next“ stay on top;
  - „Klassischer Player“ is stored per device; „Quallenkino-Player einschalten“ in the profile menu switches back.

## [12.18.7] - 2026-10-19

### Added

- Quallenkino-style details page also for episodes (series logo, „S2:F5 Title“, resume, Jellyfin buttons, „Zur Serie“, episode list of the season with the current episode highlighted) and seasons (the series page with that season selected).

## [12.18.6] - 2026-10-19

### Added

- Quallenkino-style details page: Jellyfin's detail buttons are shown in the new design – mark as watched, trailer, shuffle, instant mix, download, split versions, cancel recording and the ⋮ menu (add to collection/playlist, download, copy stream link, delete, edit metadata/images/subtitles, identify, media info, refresh). They trigger Jellyfin's own buttons, so permissions, confirmations and menus stay Jellyfin's; menus open at the new button.

## [12.18.5] - 2026-10-19

### Added

- Jellyfin Web: the details page of movies and series (also when opened from a library, the search or on phones) uses the Quallenkino-style view like the overlay on the start page: large backdrop with trailer, logo, „Abspielen“, my list, like, cast, seasons with episodes, similar titles. „Alle Optionen“ switches to Jellyfin's own details page (versions, audio/subtitles, editing …). Other types (episodes, people, collections …) keep Jellyfin's page.

## [12.18.4] - 2026-10-19

### Fixed

- **Black picture during playback** with the Quallenkino colors: the page backgrounds covered the video. They are no longer applied while Jellyfin makes the document transparent for video (`html.transparentDocument`).

### Added

- Skip like in Quallenkino: during an intro, outro, recap or preview segment (media segments, e.g. from Intro Skipper) a button „Intro überspringen“ / „Abspann überspringen“ … appears with a 5-second progress fill and then skips automatically. Cancel with × , Esc or Back. Uses Jellyfin's own skip (correct with transcoding) when available, otherwise seeks the video. Active when the start page or the colors are on; also on phones.
- Player in Quallenkino look (with the Quallenkino colors): dark gradients at the top and bottom, bigger title, white controls, slim position slider with the gradient, Jellyfin's skip button in the same style.

## [12.18.3] - 2026-10-19

### Fixed

- Profile menu: the moved header buttons are rebuilt every time the menu opens, so buttons added later by other plugins (e.g. the dice "random title" button of Jellyfin Enhanced, also when that plugin has hidden it in its own tray) are included; no duplicates.
- Phones/iOS app: the header is watched there too, so plugin buttons added later (dice) are moved into the profile menu.
- Profile menu entries look the same (light text, 44 px rows, light hover); Jellyfin's own entries are no longer blue.
- Search icon in the header is white like the others.
- Quallenkino colors for the side menu of Jellyfin 12 (MUI drawer, also in the iOS app): dark background, white entries, active entry with the gradient.

## [12.18.2] - 2026-10-19

### Changed

- Jellyfin Web: tidy header like a streaming app (when the start page is on). PCs: logo with Startseite, Serien, Filme, Live-TV, Meine Liste and „Bibliotheken ▾“ (all libraries); on the right only cast, search and profile. Phones: menu, search and profile. SyncPlay and icons of other plugins move to the top of the profile menu (they still open their own menus).
- Top 10: the big number lies over the bottom left of the poster, as in streaming apps; on phones about 3 titles per screen width.
- Phones: the hero card got an „Info“ button; the trailer fills the card (letterbox bars are cropped).
- iOS app: no own tab bar at the bottom (the app has its own bar); Safari and Android keep it.

## [12.18.1] - 2026-10-19

### Fixed

- Jellyfin Web start page: no more double titles on landscape tiles – tiles with logo/title overlay use the backdrop (no text in the image); thumb images, which usually contain the title already, are shown without overlay.
- Hero: logo limited to about 38 % width and 160 px height; the description stays visible while the trailer plays (no more gap between info line and buttons).
- Genre rows: German genre names preferred, only genres with at least 8 titles, more candidates are tried so that rows with few titles are left out.
- The reason ("Weil du … geschaut hast") only appears in the recommendation rows, not under the same title in other rows.
- Tiles without image (e.g. folders or libraries) get a gradient with the title.
- Top 10: the number stands next to the poster and is only slightly overlapped.

## [12.18.0] - 2026-10-19

### Added

- **Start page in Quallenkino style for Jellyfin Web** (browser and the Jellyfin apps for iOS/Android), injected via the plugin "File Transformation" (setting „Startseite im Quallenkino-Stil“, off by default):
  - large hero with backdrop, logo, reason, „Abspielen“/„Weitere Infos“ and the local trailer (always muted; sound button only on PCs), header transparent over the hero and dark when scrolling;
  - all rows of the TV app Quallenkino, loaded in parallel: Weiterschauen, Als Nächstes, recommended movies/series with reason, Heute im TV für dich, Top 10 with big numbers, Welten (tile → world page with filter and sorting), Jetzt im TV, „Neu in …“ per library, random genre rows, libraries;
  - PCs: arrows at the row edges and a preview card on hover (play, my list, like, more info); „Weitere Infos“ opens a detail overlay (episodes per season, similar titles, cast) instead of a new page;
  - phones like a streaming app: hero as a card with poster, logo and genres, „Abspielen“/„Meine Liste“, chips „Serien“/„Filme“/„Meine Liste“, portrait posters (about 3.3 per screen), worlds as circles, tab bar at the bottom (Startseite, Suche, Live-TV, Meine Liste, Mehr);
  - the last start page is shown immediately from the browser storage and refreshed row by row in the background; „Abspielen“ starts playback in the same browser/app (remote command to the own session, fallback: details page);
  - every user can switch back to the classic start page at the bottom of the page.
- Setting „Quallenkino-Farben“: dark blue with the violet-blue gradient for all of Jellyfin Web, including side menu, playback bar and buttons.
- Script and stylesheet are loaded with the plugin version as query (`?v=…`), so apps with a web cache (e.g. the iOS app) get updates right away.

### Changed

- Recommendations (`/LocalRecs/Recommendations`, Home Screen Sections) now include logos and genres.

## [12.17.0] - 2026-10-18

### Changed

- XMLTV matching tolerates start times differing by up to ±15 minutes (guides often shift by a few minutes, e.g. "Fack Ju Göhte" 07:20 in Jellyfin vs. 07:25 in XMLTV). With several candidates the same channel wins (channel ID and display names compared loosely with the Jellyfin channel name), then the same episode title, then the nearest start.
- "Gefällt mir" on never played titles counts only weakly (factor 0.3, no favorite boost) and is no source for "Weil du … geschaut hast". Jellyfin Enhanced sets likes as a watchlist for requested titles; such likes no longer dominate the taste profile. Likes on watched titles and dislikes are unchanged.

## [12.16.1] - 2026-10-18

### Changed

- World trailers rotate daily among the seven most recently added titles with a local trailer (stable within a day); a title pinned in the list always wins. The choice is cached per user and world, so `GET /LocalRecs/Worlds` no longer searches for trailers on every call.

## [12.16.0] - 2026-10-18

### Added

- **World trailers** like on Disney+: `GET /LocalRecs/Worlds` returns `TrailerItemId`, `TrailerItemName` and `TrailerId` per world – a visible title of the world with a local trailer (Jellyfin extras: `Trailers/` folder or `-trailer` suffix, e.g. from Trailarr) and its first trailer. Default is the most recently added title with a trailer; the world list can pin a title per world with `"trailer"` (TMDB ID, or an object with `tmdb`/`imdb`/`tvdb`/`typ`).

## [12.15.1] - 2026-10-18

### Added

- Sorting `added` (recently added to the library first) for `GET /LocalRecs/Worlds/{id}/Items`.

## [12.15.0] - 2026-10-18

### Added

- `GET /LocalRecs/Worlds/{id}/Items`: all titles of a world the signed-in user can see, including watched ones and titles that belong to the world only via the list (TMDB/IMDb/TVDB IDs, e.g. Bud Spencer & Terence Hill or the Star Trek series). Sorting `year` (newest first, default), `year-asc`, `name`, `rating`; filter `type=movies|series`; paging with `startIndex`/`limit` (max. 500). Former IDs (aliases) work too.

## [12.14.0] - 2026-10-18

### Added

- **fanart.tv logos** for worlds: logo sources `fanart:collection/{tmdbCollectionId}`, `fanart:movie/{tmdbId}`, `fanart:tv/{tvdbId}` (HD before normal, German before English before language-neutral, then likes). New setting `FanartApiKey` (personal key, stays on the server). A world can list several logos in order (`"logo": [ … ]`); the first that can be loaded is used, failed sources are retried after an hour, each source is cached separately.
- **Aliases** for worlds (`aliase` in the list): former IDs keep working in all world URLs, e.g. `harry-potter` after the rename to "Wizarding World".

## [12.13.0] - 2026-10-18

### Added

- **World logos**: field `logo` in the world list (https URL, e.g. a TMDB company logo, or a path relative to the list). `GET /LocalRecs/Worlds` returns `LogoUrl` (`/LocalRecs/Worlds/{id}/Logo`) for worlds with a logo; the endpoint serves the image without sign-in, cached on the server (`welten-logos/`, refreshed weekly, last good image kept on errors) with `Cache-Control: public, max-age=86400`. Only https sources and image files up to 2 MB; local logos must lie inside the folder of a local list.

## [12.12.0] - 2026-10-18

### Changed

- The world list moved to its own repository [Jellyfin-Welten](https://github.com/DrdotHouse2106/Jellyfin-Welten): complete from TMDB (626 titles, also announced ones), updated weekly by a GitHub Action; manual additions and exclusions are kept in `regeln.json` there and are never overwritten. New default for `WorldListSource`; configurations still pointing to the former list in this repository are switched automatically (the cached copy is reused until the first load).

## [12.11.0] - 2026-10-18

### Added

- **Maintained world list** `welten/welten.json` in this repository: per world studios, collection names, single titles (`titel`, by TMDB/IMDb/TVDB ID with optional `typ`) and exclusions (`ausschluss`, by ID or whole collection via `sammlung`). New setting `WorldListSource` (default: the list on GitHub; URL or file; empty = only the text rules). Loaded daily in the background, the last good state is kept in `welten-cache.json` and used when the source is unreachable or invalid. The library is not changed.
- **"Welten" tab** in the settings and admin API (`GET /LocalRecs/Worlds/Admin`, `GET /LocalRecs/Worlds/Admin/{id}`, `POST /LocalRecs/Worlds/Admin/Reload`): titles per world with the reason (studio, collection, list), suggestions for missing titles (other parts of the same collections) and a ready-made line for the list.
- Studio Ghibli added to the default worlds.

### Changed

- Star Wars no longer includes Indiana Jones (same studio Lucasfilm), via exclusion in the list.

## [12.10.1] - 2026-10-18

### Added

- `TmdbCollectionIds` in `GET /LocalRecs/Worlds`: TMDB IDs of the collections belonging to a world (matched by name or containing at least one title of the world), so apps can show missing parts, e.g. via Jellyseerr.

## [12.10.0] - 2026-10-18

### Added

- **Worlds** like on Disney+: movies and series grouped by studio and Jellyfin collection (partial names). Default worlds: Marvel, Star Wars, DC, Pixar, Disney, DreamWorks, Illumination, Harry Potter, Mittelerde, James Bond, Jurassic Park; editable as text (`WorldDefinitions`, one line per world `Name | Studios | Collections`), shown from `MinWorldItems` (default 5) visible titles.
- API for apps: `GET /LocalRecs/Worlds`, `GET /LocalRecs/Worlds/{id}/Recommendations?limit=N`, `GET /LocalRecs/Worlds/Recent?limit=N` (regular token). Titles are ranked per user during the daily refresh (taste profile and rating, next part of a started film series first); watched, started and disliked titles are removed when shown, new titles are appended by rating. Reasons of world titles are added to `/LocalRecs/Recommendations/Reasons`.

## [12.9.0] - 2026-10-18

### Added

- **Film series**: if a part of a Jellyfin collection (BoxSet) was watched, the next unwatched part (by release date) is put at the front of the movie row, at most a quarter of the row; started or disliked parts are skipped, the minimum rating still applies. Setting `EnableCollectionNextParts` (default on).
- **Reasons**: each movie/series recommendation gets the most similar watched title as reason ("Weil du „Frieren“ geschaut hast", similarity ≥ 0.35) or "Nächster Teil nach „…“". Shown above the title on the Home Screen Sections cards (setting `ShowRecommendationReason`, default on) and available for apps via `GET /LocalRecs/Recommendations/Reasons`. `GET /LocalRecs/Recommendations` returns the items unchanged.

### Fixed

- Sporadically failing unit test (test vectors were based on the per-process random `string.GetHashCode()`).

## [12.8.0] - 2026-10-18

### Added

- **Ignored recommendations move back**: titles recommended for more than `IgnoredRecommendationDays` (default 14, 0 = off) without being watched lose 2 % score per day, down to half. The uninterrupted recommendation period is tracked in `feedback.json` (restarts after a gap of 7 days).
- **Abandoned movies as weak dislike**: movies stopped before 25 % of the runtime and not resumed for 3 days pull similar titles down (half as strong as "Gefällt mir nicht"). They do not count as watched items.
- **Genre variety** for movie and series rows: at most a third from the same main genre, filled up with the next best titles (as in "Heute im TV für dich").
- **No repeats of seen episodes** in "Heute im TV für dich": episodes already watched live or in the library (matched by show and episode title) are skipped; the next new episode is shown instead.

## [12.7.1] - 2026-10-17

### Added

- **Credits API for live TV**: `GET /LocalRecs/LiveTv/Program/{programId}/Credits` and `GET /LocalRecs/LiveTv/Credits?ids=a,b,c` (max. 200) return actors with roles, directors, writers, year, country, on-screen episode number and IMDb/TMDb IDs from the XMLTV source. Regular token with live TV access; `Matched: false` (HTTP 200) if the XMLTV file has no data, 404 for unknown program IDs.
- XMLTV source also reads actor roles, `<writer>`, `<episode-num>` (onscreen, xmltv_ns, imdb.com, themoviedb.org).

## [12.7.0] - 2026-10-17

### Added

- **Actors from an XMLTV file** (new setting `LiveTvXmltvSource`, path or http(s) URL, `.xml` or `.xml.gz`): Jellyfin stores no people for live TV programs. The plugin reads actors (max. 10), directors, production year and country from the given XMLTV file and matches them by start time (UTC, minute) and title, using the episode title if several programmes match. Used for the candidates of "Heute im TV für dich" and when recording watched programs. Reloaded in the background when the file changes or every 6 hours; on errors the last good state is kept.
- When the XMLTV source is set, the main actors and directors of watched library movies also feed the live TV interest profile, so movies with favourite actors rank higher in "Heute im TV für dich".
- Status shows the XMLTV source (programmes, with people, last load, error).

## [12.6.0] - 2026-10-17

### Added

- **Thumbs up/down**: "Gefällt mir" (Jellyfin `Likes = true`) counts like a favorite, even for titles not watched yet. "Gefällt mir nicht" (`Likes = false`) is never recommended and pulls similar titles down in the taste profile. Set in the TV app [Jellyfin-TV-Client](https://github.com/DrdotHouse2106/Jellyfin-TV-Client) on the detail page.
- **Top 10 API**: `GET /LocalRecs/Top10?type=all|movies|series&days=60&limit=10` returns the most watched movies and series of all users (more different viewers first, then more plays). No admin rights needed; only titles the signed-in user may see, no user names.

## [12.5.0] - 2026-10-16

### Added

- **API for TV apps**: `GET /LocalRecs/Recommendations?type=movies|series|livetv&limit=N` returns the recommendations of the signed-in user (same items as the home screen rows, no admin rights needed, works without Home Screen Sections). Used by the Android TV / Fire TV app [Jellyfin-TV-Client](https://github.com/DrdotHouse2106/Jellyfin-TV-Client).

## [12.4.2] - 2026-10-16

### Added

- **Minimum rating** (`MinCommunityRating`, default 5.0, 0 = off): weakly rated movies and series are no longer recommended; titles without a rating are kept. The row is still filled up with the next best titles.
- **Rating weight** (`RatingQualityWeight`, default 0.15): well rated titles rank higher among similarly matching ones (independent of rating proximity).
- **Live TV diagnostics** in the status: playback events since server start (of which live TV), last time no program was found in the guide, and a list of the recently seen playbacks (user, client, type, title, recognized as live TV). The first detected live TV playback is logged.

### Changed

- TV cards are consistent: line 1 is the title (series with episode, e.g. "The Rookie: Leben und Tod"; sports with the pairing first), line 2 always shows time and channel.

## [12.4.1] - 2026-10-16

### Added

- Button "Auswertung herunterladen (JSON)" in the "Auswertung" tab.

## [12.4.0] - 2026-10-16

### Added

- **Broadcast time on the cards** of "Heute im TV für dich": the second line shows e.g. "Heute 20:15 · ZDF", "Morgen 09:10 · RTL", "Sa 14:00 · Das Erste" or "Läuft bis 15:00 · ARTE" (new setting `LiveTvTimeZone`, default Europe/Berlin). For sports the pairing comes first in the title.
- **Regular shows**: a show watched live on at least `LiveTvRegularDays` (default 3) different days (e.g. "Die Sendung mit der Maus") gets a bonus, is always included and may be up to 7 days ahead.
- **Evaluation**: recommendations and later watching are recorded (`feedback.json`); new tab "Auswertung" and `GET /LocalRecs/Evaluation?days=N` with recommended/watched/hit rate/average days per section and the latest hits.
- Live TV history retention (`LiveTvHistoryDays`) is configurable in the UI up to 3650 days; the recency half-life can be set up to 3650 days.

### Fixed

- **Live TV tracking with clients that do not report progress**: active sessions are now checked every minute in addition to playback events (status shows currently running live TV).
- **Duplicate movies/series** (several versions of the same title) are shown once (provider IDs, otherwise name + year).
- "Heute im TV für dich" is sorted chronologically and limited to a third per main genre (previously 17 of 20 were comedies, sorted in blocks).
- **Recalculation after plugin updates**: on startup recommendations are recomputed if they were created by another plugin version or are older than 24 hours.

## [12.3.3] - 2026-10-16

### Fixed

- **Empty home screen with Home Screen Sections**: the section IDs were GUIDs starting with a digit. Home Screen Sections uses the ID as CSS class name (`querySelector('.' + id + '[data-page="1"]')`), which threw a `SyntaxError` in the browser and aborted the whole home screen. The sections now use the IDs `LocalRecsMovies`, `LocalRecsShows` and `LocalRecsLiveTv`.
- **Migration**: on startup the old IDs are replaced in the Home Screen Sections admin settings (`SectionSettings`) and in the per-user settings (`ModularHomeSettings.json`, backup `ModularHomeSettings.json.bak-localrecs`), so nothing has to be re-enabled.

### Known

- Home Screen Sections still logs "No translation found for key 'LocalRecs…'" because it looks up the section ID in its own translation packs; the German titles from the plugin settings are used as fallback. The warning is harmless.

## [12.3.2] - 2026-10-16

### Changed

- **Sport detection** for "Heute im TV für dich" based on real EPG data: the sport is detected from genres first ("Fußball", "1. Bundesliga", "Handball", …), then from title/episode title if the program is a sports program or has no genre ("Bundesliga 26/27", "Bundesliga: …", "Fußball: Champions League"). Sports programs are recommended if the sport matches what the user watched, so football fans get football from all providers (Sky, DAZN, Sportdigital) but no handball, golf or tennis.
- Several sports broadcasts with the same title (e.g. multiple Champions League games) are shown individually (deduplicated by title + pairing instead of title only).
- Short abbreviations (NFL, ATP, …) only match whole words; titles of non-sports programs are not used for sport detection (e.g. "Tatort: Bundesliga-Mord").

## [12.3.1] - 2026-10-16

### Fixed

- "Heute im TV für dich": sports programs are only recommended if their title matches a watched title (e.g. "Fußball"). Previously the shared genre "Sport" made handball, golf or tennis show up for football fans.

## [12.3.0] - 2026-10-16

### Added

- **Live TV tracking**: playback reports of all clients (including native TV apps) are evaluated; for live TV the running program is looked up in the EPG and watched minutes are counted per broadcast. Metadata (title, series, genres, people, year) is copied at watch time because Jellyfin deletes old EPG entries. Stored in `plugins/LocalRecs/livetv-history.json`, saved every 5 minutes, kept 180 days. Zapping below `LiveTvMinMinutes` (default 3) and `LiveTvExcludedGenres` (default "Nachrichten, News, Wetter") are ignored. Channel switching (e.g. football on several channels) is counted per broadcast and adds up via title/genre.
- **"Heute im TV für dich"**: third home screen section with upcoming programs (next `LiveTvLookaheadHours`, default 24) ranked by an interest profile built from live TV minutes and library history (watched movies, series with watched episodes). Each show appears once (next airing); already watched broadcasts are skipped.
- Titles watched live for at least `LiveTvTitleMatchMinutes` (default 15) that also exist in the library count as watched for the library recommendations.
- New settings in the "Startseite" tab; status shows the number of tracked broadcasts.

## [12.2.0] - 2026-10-16

### Changed (breaking)

- **Recommendations are shown as home screen rows instead of per-user libraries.** The plugin registers the sections "Empfohlene Filme für dich" and "Empfohlene Serien für dich" with the [Home Screen Sections](https://github.com/IAmParadox27/jellyfin-plugin-home-sections) plugin. The sections return the real library items for the requesting user: full metadata, shared watch state, no duplicates in "Continue Watching", no library scan and no extra libraries. Requires Home Screen Sections, File Transformation and Plugin Pages; native TV apps do not show the rows.
- Recommendations are stored per user in `plugins/LocalRecs/recommendations.json` and survive restarts. Watched or started items are filtered out at request time. The first calculation starts automatically after installation.
- Recommendation libraries and symlink folders created by older versions are removed automatically on startup (media files are untouched), and their IDs are removed from users' library access lists.
- Removed: symlink/virtual library management, play status sync, automatic library creation and access management (including the settings `AutoCreateLibraries`, `AutoManageLibraryAccess`, `MovieLibraryNameTemplate`, `TvLibraryNameTemplate`) and the endpoints `Setup/Paths` and `Setup/Provision`. New: `MovieSectionTitle`, `TvSectionTitle` and `GET /LocalRecs/Status`.
- The "Setup" tab of the configuration page is now "Startseite" with connection status and row titles.
- The Windows symlink requirement no longer applies.

## [12.1.1] - 2026-10-16

### Changed

- Libraries created after the access switch are **no longer granted automatically** to users that previously had "access to all libraries". The admin grants new libraries per user (useful for libraries meant for a single user). The internal settings `ManagedAllLibrariesUserIds` and `KnownLibraryIds` were removed.

## [12.1.0] - 2026-10-16

### Added

- **Automatic library setup**: the plugin now creates the two recommendation libraries (movies and TV) for every user by itself – on server start, when a user is created, before every recommendation refresh, and via the new "Speichern und jetzt einrichten" button (`POST /LocalRecs/Setup/Provision`). Existing libraries are detected by path and reused. When a user is deleted, their recommendation libraries are removed.
- **Automatic library access**: every user only sees their own recommendation libraries. Users with "access to all libraries" are switched to an explicit list of all regular libraries plus their own recommendations. Already restricted users keep their selection.
- New settings in the Setup tab: `AutoCreateLibraries`, `AutoManageLibraryAccess`, `MovieLibraryNameTemplate`, `TvLibraryNameTemplate` (defaults: "Empfohlene Filme – {user}", "Empfohlene Serien – {user}").

### Changed

- The Setup tab of the configuration page is now in German and shows a per-user status table instead of manual instructions (manual paths are still shown when automatic creation is disabled).
- New recommendation libraries are created with chapter and trickplay image extraction disabled, because their files are only symlinks to the real library.

## [12.0.0] - 2026-10-16

### Changed

- **Jellyfin 12 compatibility**: the plugin now targets .NET 10 and the Jellyfin 12.0.0 packages (`targetAbi` `12.0.0.0`). Verified on a Jellyfin 12.2 server: plugin loads, setup API and configuration page work, refresh and benchmark tasks complete and recommendation symlinks are created.
- **Version scheme aligned with Jellyfin**: this fork is versioned 12.x (previously 0.x upstream). Jellyfin treats `targetAbi` only as a *minimum* server version, so 10.11-targeted upstream releases would otherwise be offered as updates on Jellyfin 12 when both repositories are configured. A 12.x version number always ranks above upstream releases. The plugin ID is unchanged, so an installed upstream version upgrades in place.
- `manifest.json` only lists Jellyfin-12 releases; the old 10.11 versions (0.2–0.6.1) were removed from the catalog.
- CI now uses the .NET 10 SDK.

### Internal

- `RecommendationEngineTests` use dictionary-backed mocks for `GetItemById`/`GetUserData` instead of one Moq setup per item (the 2000-item performance test took >20 s because Moq scans setups linearly).

### Upgrade Notes

- **Requires Jellyfin 12.0 or newer.** Servers on Jellyfin 10.11.x should stay on 0.6.1.

## [0.6.1] - 2026-05-30

### Fixed

- **Jellyfin 10.11.9+ compatibility (#17, fixes #21)**: the recommendation refresh, benchmark, setup, and play-status sync tasks no longer crash with `MissingMethodException: IUserManager.get_Users()`. Jellyfin 10.11.9 removed the `IUserManager.Users` property as part of its EFCore refactor ([jellyfin#15368](https://github.com/jellyfin/jellyfin/pull/15368)); all six call sites now use `GetUsers()`. **This release requires Jellyfin 10.11.9 or newer** (see Upgrade Notes).
- **TV series recency (#19)**: a series is now weighted by the date of its most recently watched episode. Previously every watched series was treated as watched *today* — Jellyfin never sets `LastPlayedDate` on the series item itself — which inflated TV influence on the taste profile regardless of when it was actually watched.
- **Config page numeric fields (#22)**: numeric settings saved as `0` no longer silently revert to their hardcoded defaults on the next page load (JavaScript `||` treated `0` as falsy).

### Changed

- **Recent-watch emphasis replaces rewatch boost (#20)**: the play-count–based rewatch boost is replaced by a recency-driven `decay²` amplification (`weight = decay × (1 + RecentWatchBoost × decay)`). Jellyfin's `PlayCount` increments on every stop/start of a stream and is near-useless at the series level, so recency is now used as the preference-strength proxy (a genuine re-watch resets recency anyway). The `RewatchBoost` setting (default 1.5) is replaced by **`RecentWatchBoost`** (default 1.0); the old value is dropped on first save. Set `RecentWatchBoost = 0` to disable the emphasis entirely.

### Internal

- Removed the now-unused `WatchRecord.PlayCount` field (#25) and added regression tests covering the TV-series recency path (#24).

### Upgrade Notes

- **Requires Jellyfin 10.11.9.0 or newer.** This release targets ABI `10.11.9.0` and is **not** compatible with 10.11.0–10.11.8 (the `GetUsers()` API does not exist there). Jellyfin's plugin catalogue will only offer this update to servers running 10.11.9+; servers on older 10.11.x builds should remain on 0.6.0 until they update Jellyfin.
- Recommendation ranking will shift on upgrade: the move to recency-based emphasis (and the series-recency fix) changes how watch history is weighted. Recommendations regenerate on the next scheduled refresh.

### Credits

- Huge thanks to [@PascalGodin](https://github.com/PascalGodin), who contributed the bulk of this release — the 10.11.9 compatibility fix (#17), the TV-series recency fix (#19), the recent-watch emphasis redesign (#20), and the config-page zero-value fix (#22).

## [0.6.0] - 2026-04-15

### Changed

- **Virtual libraries now use filesystem symlinks instead of `.strm` files (#13)**. Fixes transcoded playback on Jellyfin 10.11.7+, which silently rejects local paths in `.strm` files as part of security advisory [GHSA-j2hf-x4q5-47j3](https://github.com/jellyfin/jellyfin/security/advisories/GHSA-j2hf-x4q5-47j3). Symlinks have the source file's real extension, so Jellyfin's media pipeline treats them as regular media — transcoding, probing, and artwork discovery all work natively.
- **Artwork is now symlinked from the source folder** (`poster.jpg`, `fanart.jpg`, etc.) instead of being copied. Custom artwork on source items propagates automatically.
- **Trailer discovery delegated to Jellyfin.** Plugin symlinks trailer files by name; Jellyfin's scanner handles the rest.

### Removed

- **`ImageSyncService`** and its associated configuration (`EnableImageSync`, `SyncBackdrops`). Symlinked artwork supersedes the copy-based approach.
- **Custom trailer scanning logic** (~65 lines) and the video-extension heuristic.

### Fixed

- **`tvshow.nfo` written for series folders** so Jellyfin's scanner reliably identifies them as Series instead of rendering individual episodes as standalone items.
- **Series poster rendering**: artwork now resolved via `BaseItem.GetImagePath` (which works for metadata-cache storage) rather than scanning the source folder.
- **Additional artwork aliases** (`folder.jpg`, `backdrop.jpg`) symlinked alongside `poster.jpg`/`fanart.jpg` to suppress Jellyfin core warnings for conventional filenames it probes.
- **Reduced log noise**: per-user/per-item progress messages demoted from INFO to DEBUG. Refresh-level summary lines remain at INFO.

### Upgrade Notes

- **Linux / Docker-on-Linux:** No action required. Virtual libraries regenerate on the next scheduled refresh.
- **Windows hosts:** Jellyfin must run as Administrator **or** Windows Developer Mode must be enabled (Settings → Privacy & security → For developers). Without one of these, the plugin logs `Access denied creating symlink` and the virtual libraries remain empty. See README Troubleshooting section.
- Existing `.strm`-based virtual libraries are cleared and rebuilt on the next recommendation refresh — no manual migration needed.

## [0.5.3] - 2026-03-23

### Fixed

- **User Library Access Filtering (#10)**: Recommendations now respect per-user library access. Items from libraries a user cannot access (including disabled libraries) are excluded from both personalized and cold-start recommendation paths.

## [0.5.2] - 2026-02-08

### Fixed

- **Playback Freeze from Recommendations (#8)**: Playing items from recommendation libraries no longer freezes playback. The plugin was causing a storm of database writes every ~10 seconds during active playback by syncing every position update to the source library.

### Changed

- **Deferred Removal**: Virtual library items are never removed from event handlers. Watched items remain in recommendation libraries until the next scheduled refresh cleans them up naturally.
- **SaveReason Filtering**: Only meaningful events (PlaybackFinished, TogglePlayed, UpdateUserRating) trigger play status sync. PlaybackStart and PlaybackProgress events are ignored entirely.
- **Code Cleanup**: Removed dead removal code (RemoveVirtualLibraryItem, FindSeriesFolderForItem, TriggerLibraryScan, active session tracking).

### Known Issues

- Partially watched recommendations may appear twice in "Continue Watching" / "Next Up" (once for the .strm item, once for the source). Resolves on next recommendation refresh.

## [0.4.0] - 2025-12-28

### Added

- **Decade-Based Temporal Similarity**: Recommendations now consider content from similar time periods using categorical decade grouping (1980s, 1990s, etc.) instead of continuous year normalization
  - Improves temporal relevance alongside existing genre/actor/director similarity features
  - Tested with production data: ~12 decades extracted from 970 items
  - Observable impact: 24% of movie recommendations changed, 8% of TV recommendations changed

### Fixed

- **In-Progress Series Filtering**: TV series with unwatched episodes no longer appear in recommendations (prevents recommending shows you're currently watching)

## [0.3.0] - 2025-12-27

### Fixed

- **Series Filtering**: Fully watched series no longer appear in recommendations. Previously relied on unreliable `userData.Played` flag; now queries for unwatched episodes directly
- **Play Status Sync**: Virtual library items now correctly reflect source library watch status when scanned by Jellyfin

### Added

- **Play Status Sync on Item Add**: When Jellyfin scans new virtual library items, their play status is automatically synced from the source library via `ItemAdded` event
- **Play Status Sync on Startup**: Existing virtual library items sync play status from source library when plugin initializes
- **Rating Proximity Scoring**: Optional feature to boost recommendations with similar community/critic ratings to user's watched content

### Changed

- Refactored `PlayStatusSyncService` to reduce code duplication with extracted helper methods
- Reduced debug logging noise in production for cleaner logs
- Removed ineffective sync call from recommendation refresh task (items aren't indexed yet when it runs)

### Removed

- **NFO File Generation**: Removed NFO metadata files as Jellyfin doesn't read NFO files for .strm content (metadata comes from the source library item)

## [0.2.1] - 2025-12-26

### Fixed

- **NFO Encoding**: Fixed XML encoding from UTF-16 to UTF-8 so Jellyfin properly reads metadata (runtime, etc.)
- **Cast & Crew**: NFO files now include actors, directors, and writers from source media
- **Stream Details**: NFO files now include video/audio/subtitle stream information for proper stream selector display

### Added

- **FileInfo Section**: NFO files now contain `<fileinfo><streamdetails>` with codec, bitrate, resolution, framerate, language, and channel information

## [0.2.0] - 2025-12-26

### Added

- **NFO Metadata Support**: Virtual library items now include NFO files with full metadata (runtime, ratings, genres, studios, tags, provider IDs)
- **Local Trailer Support**: Trailers from source media are now linked in virtual libraries using `-trailer.strm` files
- **Movie Folder Structure**: Movies now use proper folder structure with NFO files for better metadata support

### Fixed

- Copy buttons on setup page now work with fallback clipboard support for broader browser compatibility
- Manifest now correctly references ZIP file instead of raw DLL

### Changed

- Improved README with detailed installation instructions and algorithm documentation
- Simplified bug report template

## [0.1.0] - 2025-12-26

### Initial Beta Release

Privacy-first personalized recommendations for Jellyfin based on local watch history.

#### Features

- **Per-User Personalization**: Each user receives recommendations tailored to their viewing history
- **Content-Based Filtering**: Uses TF-IDF embeddings and cosine similarity to find similar content
- **Virtual Library Integration**: Recommendations appear as dedicated libraries accessible from all Jellyfin clients (web, mobile, Roku, etc.)
- **Privacy-First Design**: All processing happens locally on your server with zero external dependencies or tracking
- **Configurable Weighting**:
  - Favorite boost (default 2.0x)
  - Rewatch boost (default 1.5x)
  - Recency decay with configurable half-life (default 365 days)
- **Smart Filtering**:
  - Abandoned series exclusion (configurable threshold, default 90 days)
  - Minimum watch history requirement (default 3 items)
  - Excludes already-watched content
- **Flexible Updates**:
  - Daily scheduled task (configurable time)
  - Manual refresh available anytime
- **Performance Optimized**: Handles libraries of 2,000+ items efficiently with vocabulary limiting and parallel processing

#### Technical Details

- **Target**: Jellyfin Server 10.11.5+
- **Runtime**: .NET 9.0
- **Target ABI**: 10.11.0.0
- **Architecture**: Content-based filtering with TF-IDF, cosine similarity, and weighted user profiles
- **Storage**: Per-user .strm files in plugin data directory

#### Supported Metadata

- Genres
- Actors (top 500 by frequency)
- Directors
- Tags (top 500 by frequency)
- Content Ratings
- Release Years

#### Known Limitations

- Requires manual one-time library setup per user (5-10 minutes)
- Cold start: Users with fewer than 3 watched items receive popular content recommendations
- No collaborative filtering (recommendations based solely on individual user's history)
- Series recommendations based on series-level metadata only (not individual episodes)

[0.4.0]: https://github.com/rdpharr/jellyfin-plugin-localrecs/releases/tag/v0.4.0
[0.3.0]: https://github.com/rdpharr/jellyfin-plugin-localrecs/releases/tag/v0.3.0
[0.2.1]: https://github.com/rdpharr/jellyfin-plugin-localrecs/releases/tag/v0.2.1
[0.2.0]: https://github.com/rdpharr/jellyfin-plugin-localrecs/releases/tag/v0.2.0
[0.1.0]: https://github.com/rdpharr/jellyfin-plugin-localrecs/releases/tag/v0.1.0
