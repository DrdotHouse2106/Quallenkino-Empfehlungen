# „Dein Kinojahr“ – Schnittstelle und Darstellung (ab 12.66.0)

Jahresrückblick je Profil: `GET /LocalRecs/YearInReview`. Diese Datei ist die verbindliche Beschreibung für das
Web-Modul des Plugins und für die Apps (Fernseh-App, webOS). Code: `Jellyfin.Plugin.LocalRecs/YearInReview/`,
Tests: `Jellyfin.Plugin.LocalRecs.Tests/Unit/YearInReviewTests.cs`.

## Anfrage

```
GET /LocalRecs/YearInReview?year=2026
```

- Normales Jellyfin-Token (Header `Authorization: MediaBrowser … Token="…"` bzw. `X-Emby-Token`), kein Admin nötig.
- Es zählt **immer der Benutzer des Tokens**. `userId` wird ignoriert (auch für Administratoren); ein Server-API-Schlüssel
  ohne Benutzer bekommt 400.
- `year` optional. Ohne `year`: das laufende Jahr, im Januar das Vorjahr. Jahre vor 2000 oder in der Zukunft: `available:false`.
- Optional `utcOffsetMinutes=60` (Versatz der App, wie bei den anderen `/LocalRecs`-Endpunkten) oder `timeZone=Europe/Berlin`.
  Danach richten sich Jahresgrenze, Monat und Tage. Ohne beides gilt die Zeitzone des Servers. +60/+120 wird als deutsche Zeit gelesen.
- Antwort mit `Cache-Control: no-store`. Der Server rechnet höchstens alle 10 Minuten neu (je Benutzer, Jahr und Zeitzone).
- Ob der Server den Endpunkt kennt: `GET /LocalRecs/Web/Config` meldet `"YearInReview": true`. Ältere Plugin-Versionen
  antworten auf `/LocalRecs/YearInReview` mit 404.

## Antwort

Feldnamen immer klein geschrieben wie unten (fest im Code, unabhängig von Jellyfins sonstiger Schreibweise).
Felder ohne Wert **fehlen** (kein `null`).

```json
{
  "year": 2026,
  "available": true,
  "basis": "lastPlayed",
  "journalSince": "2026-12-09",
  "hours": 123.4,
  "movies": 42,
  "episodes": 310,
  "series": 18,
  "topGenres": [{ "name": "Krimi", "count": 31 }],
  "topItems": [{ "id": "<Jellyfin-Item-Id ohne Bindestriche>", "name": "…", "type": "Movie", "count": 3, "minutes": 210 }],
  "topPeople": [{ "name": "…", "count": 7 }],
  "busiestMonth": 3,
  "longestStreakDays": 9,
  "firstItem": { "id": "…", "name": "…", "type": "Series", "date": "2026-01-02" }
}
```

Zu wenig Daten (weniger als 5 gesehene Filme und Folgen zusammen im Jahr):

```json
{ "year": 2026, "available": false }
```

| Feld | Bedeutung |
|---|---|
| `year` | das ausgewertete Jahr |
| `available` | `false` = zu wenig Daten; dann fehlen alle Felder außer `year` (und ggf. `basis`, `journalSince`) |
| `basis` | woher die Zahlen kommen: `lastPlayed` (nur Jellyfins „zuletzt gesehen“, kein Journal-Eintrag im Jahr), `mixed` (Journal ab einem Tag im Jahr, davor „zuletzt gesehen“), `journal` (das Journal lief schon vor Jahresbeginn). Steht auch bei `available:false` dabei |
| `journalSince` | Tag (`JJJJ-MM-TT`), seit dem das Plugin Wiedergaben mitschreibt; fehlt, solange es kein Journal gibt |
| `markedByHand` | Anzahl Titel, die nicht zählen, weil sie von Hand als „gesehen“ markiert wurden (ab 12.66.1, siehe unten); fehlt bei 0 |
| `hours` | Stunden, eine Nachkommastelle |
| `movies` | verschiedene gesehene Filme |
| `episodes` | verschiedene gesehene Folgen |
| `series` | verschiedene Serien, aus denen mindestens eine Folge gesehen wurde |
| `topGenres` | bis zu 5, `count` = Zahl der gesehenen Filme und Serien mit diesem Genre (eine Serie zählt einmal) |
| `topItems` | bis zu 10, nach `minutes` absteigend. `type` ist `Movie` oder `Series`. `id` = Film bzw. Serie (für Bilder: `/Items/{id}/Images/Primary`). `count` = bei Serien gesehene Folgen, bei Filmen Wiedergaben (ohne Journal immer 1). `minutes` = gesehene Minuten, gerundet |
| `topPeople` | bis zu 5 Darsteller, `count` = Zahl der gesehenen Filme und Serien, in denen sie mitspielen (nur die ersten 10 Darsteller je Titel, mindestens 2 Titel). Fehlt, wenn keine Personen hinterlegt sind |
| `busiestMonth` | Monat 1–12 mit den meisten Minuten |
| `longestStreakDays` | längste Folge von Tagen hintereinander mit mindestens einem Titel |
| `firstItem` | erster gesehener Titel des Jahres; bei Folgen stehen `id` und `name` der Serie drin, `type` = `Movie` oder `Series`, `date` = `JJJJ-MM-TT` (Ortszeit) |

## Wie genau die Zahlen sind (bitte in der Oberfläche ehrlich benennen)

Jellyfin speichert je Benutzer und Titel nur „gesehen“, die Zahl der Wiedergaben insgesamt und das **Datum der letzten
Wiedergabe** – keine Abspielhistorie. Deshalb:

- **`basis: "lastPlayed"` (alles vor dem Journal):** Ein Titel zählt für das Jahr, in dem er **zuletzt** gesehen wurde,
  und zwar einmal mit seiner vollen Laufzeit. Folgen daraus:
  - Wer einen Titel aus dem Jahr später noch einmal schaut, verschiebt ihn ins spätere Jahr bzw. auf den späteren Tag.
  - Mehrfach Gesehenes zählt nur einmal; abgebrochene Titel zählen gar nicht.
  - Von Hand als „gesehen“ markierte Titel: Jellyfin setzt dabei das Datum auf „jetzt“. Fallen mehr als 3 Titel in
    dieselbe Minute, war das ein Markieren von Hand; diese Titel zählen nicht (ab 12.66.1, Anzahl in `markedByHand`).
    Einzeln markierte Titel lassen sich nicht erkennen und zählen weiter mit.
  - `hours` ist die Summe der Laufzeiten, nicht die wirklich geschaute Zeit.
  - `longestStreakDays` ist eine Untergrenze, `firstItem` der früheste Titel, dessen letzte Wiedergabe im Jahr liegt.
  - Passender Text für die Oberfläche: „Aus dem, was du zuletzt gesehen hast“ bzw. „rund 123 Stunden“.
- **Journal (ab Plugin 12.66.0):** Das Plugin schreibt ab dem Update jede Wiedergabe mit (Titel, Beginn, tatsächlich
  gelaufene Sekunden ohne Pausen, zu Ende gesehen ja/nein). Für Titel mit Journal-Einträgen im Jahr gelten nur diese:
  echte Minuten, Wiederholungen zählen, die Tage stimmen. Titel ohne Journal-Eintrag im Jahr kommen weiter aus
  „zuletzt gesehen“. Ab `journalSince` sind die Zahlen also genau, davor Näherung (`basis: "mixed"`); ein Jahr, das ganz
  nach `journalSince` liegt, hat `basis: "journal"`.
- Das Journal schreibt nur mit, wenn „Verhalten“ auf dem Server eingeschaltet ist und der Benutzer es nicht abgeschaltet
  hat („Was Quallenkino sich merkt“). Ohne Journal bleibt es bei der Näherung.

## Sichtbarkeit

Nur Titel, die das Profil jetzt sehen darf (Bibliothekszugriff und Altersfreigabe über Jellyfins Benutzerabfragen).
Titel, die inzwischen gelöscht oder gesperrt sind, fehlen in allen Zahlen.

## Nicht geliefert

- Kein Vergleich mit anderen Profilen, keine Rangliste über Profile.
- Keine Uhrzeiten („Nachteule“), keine Geräte.
- Live-TV zählt nicht mit (nur Filme und Serienfolgen aus den Bibliotheken).

## Darstellung (verbindlich für alle Clients: Jellyfin-Web/iOS-App, Fernseh-App, webOS)

Ziel: Der Rückblick sieht überall gleich aus und heißt überall gleich. Das Web-Modul des Plugins
(`Web/localrecs-web.js`, also auch die Jellyfin-iOS-App) baut die Seite genau so. Keine neue Optik: nur die vorhandenen
Bausteine und Farben des jeweiligen Clients (Dialog bzw. Seite wie „Was Quallenkino sich merkt“, Zeile mit Rangziffern
wie „Top 10 bei euch“, Chips wie bei den Filtern). Begriffe wie in der Fernseh-App: „Filme“, „Serien“, „Folgen“,
„Titel“, „Besetzung“; englisch „Movies“, „Shows“, „episodes“, „titles“, „Cast“. Anrede „du“.

### Wo der Rückblick erscheint

1. **Startseite, nur vom 1. Dezember bis 31. Januar** (Ortszeit des Geräts) und nur bei `available: true`:
   ein Hinweis direkt **nach „Weiterschauen“ und „Als Nächstes“**, vor den Empfehlungszeilen.
   Anfrage ohne `year` (der Server nimmt im Dezember das laufende Jahr, im Januar das Vorjahr); das Jahr für den Titel
   steht in der Antwort (`year`).
   - Überschrift der Zeile: DE `Dein Kinojahr {year}` · EN `Your year in film {year}`
   - Eine Kachel/Karte mit Text: `{Stunden} · {Filme} · {Folgen}` (Formate unten, Teile mit 0 weglassen),
     z. B. `rund 123 Stunden · 42 Filme · 310 Folgen`
   - Knopf bzw. Aktion der Karte: DE `Rückblick ansehen` · EN `View review`
   - Bei `available: false`, Fehler oder 404 (altes Plugin): nichts anzeigen, kein Platzhalter.
2. **Menüpunkt, das ganze Jahr:** im Profil- bzw. Benutzermenü bei den Quallenkino-Einträgen
   (im Web neben „Was Quallenkino sich merkt“). DE `Dein Kinojahr` · EN `Your year in film`.
   Öffnet den Rückblick ohne `year` (Standardjahr des Servers). Nur anzeigen, wenn `/LocalRecs/Web/Config`
   `"YearInReview": true` meldet.

### Aufbau der Seite (Reihenfolge fest)

| Nr. | Abschnitt | DE | EN |
|---|---|---|---|
| 1 | Titel | `Dein Kinojahr {year}`; läuft das Jahr noch (`year` = aktuelles Kalenderjahr): `Dein Kinojahr {year} – bisher` | `Your year in film {year}`; laufendes Jahr: `Your year in film {year} – so far` |
| 2 | Unterzeile (nach `basis`) | `lastPlayed`: `Aus dem, was du zuletzt gesehen hast.` · `mixed`: `Bis {journalSince} aus dem, was du zuletzt gesehen hast, seitdem genau mitgezählt.` · `journal`: `Genau mitgezählt.` | `lastPlayed`: `Based on what you watched last.` · `mixed`: `Until {journalSince} based on what you watched last, counted exactly since then.` · `journal`: `Counted exactly.` |
| 3 | Kennzahlen, vier Kacheln nebeneinander in dieser Reihenfolge: große Zahl, darunter das Wort | `Stunden` · `Filme` · `Folgen` · `Serien` (Einzahl: `Stunde`, `Film`, `Folge`, `Serie`) | `hours` · `movies` · `episodes` · `shows` (Einzahl: `hour`, `movie`, `episode`, `show`) |
| 4 | Top-Titel: Zeile mit Rangziffern 1–10 in der gelieferten Reihenfolge (`topItems`), Poster des Titels, darunter Name und eine Zeile (siehe unten). Auswahl öffnet die Detailseite des Films bzw. der Serie | Überschrift `Deine Top-Titel` | `Your top titles` |
| 5 | Genres: bis zu 5 Chips in der gelieferten Reihenfolge, Text `{name} · {count}` | Überschrift `Deine Genres` | `Your genres` |
| 6 | Besetzung: bis zu 5 Einträge in der gelieferten Reihenfolge, Text `{name} · in {count} Titeln` | Überschrift `Deine Besetzung des Jahres`; Eintrag `{name} · in {count} Titeln` | `Your cast of the year`; `{name} · in {count} titles` |
| 7 | Außerdem: bis zu drei Textzeilen in dieser Reihenfolge (siehe unten) | Überschrift `Außerdem` | `Also` |
| 8 | Fußnote, klein und gedämpft (nach `basis`, siehe unten) | | |

Zeile unter einem Top-Titel:

| Fall | DE | EN |
|---|---|---|
| Film, `count` ≤ 1 | `{Dauer}` | `{duration}` |
| Film, `count` > 1 | `{count}-mal gesehen · {Dauer}` | `watched {count} times · {duration}` |
| Serie | `{count} Folgen · {Dauer}` (bei 1: `1 Folge`) | `{count} episodes · {duration}` (bei 1: `1 episode`) |

Zeilen unter „Außerdem“:

| Feld | DE | EN |
|---|---|---|
| `busiestMonth` | `Dein stärkster Monat: {Monatsname}` (z. B. `März`) | `Your busiest month: {month name}` (e.g. `March`) |
| `longestStreakDays` (nur ab 2) | `basis: journal`: `Am längsten am Stück: {n} Tage hintereinander` · sonst: `Am längsten am Stück: mindestens {n} Tage hintereinander` | `journal`: `Longest streak: {n} days in a row` · sonst: `Longest streak: at least {n} days in a row` |
| `firstItem` | `Dein erster Titel des Jahres: {name} ({Datum})` | `Your first title of the year: {name} ({date})` |

Fußnote:

| `basis` | DE | EN |
|---|---|---|
| `lastPlayed`, ohne `journalSince` | `Jellyfin merkt sich je Titel nur, wann du ihn zuletzt gesehen hast. Deshalb zählt jeder Titel einmal mit seiner vollen Laufzeit – in dem Jahr, in dem du ihn zuletzt gesehen hast.` | `Jellyfin only remembers when you last watched a title. So every title counts once with its full runtime – in the year you last watched it.` |
| `lastPlayed`, mit `journalSince` | wie oben, dazu: ` Seit dem {journalSince} zählt Quallenkino genau mit.` | as above, plus: ` Since {journalSince} Quallenkino counts exactly.` |
| `mixed` | `Bis zum {journalSince} zählt jeder Titel einmal mit seiner vollen Laufzeit (Jellyfin merkt sich nur, wann du einen Titel zuletzt gesehen hast). Seitdem zählt Quallenkino genau mit.` | `Until {journalSince} every title counts once with its full runtime (Jellyfin only remembers when you last watched a title). Since then Quallenkino counts exactly.` |
| `journal` | keine Fußnote | no footnote |
| zusätzlich bei `markedByHand` (auch bei `journal`) | ` {markedByHand} Titel nicht gezählt, weil von Hand als gesehen markiert.` | ` {markedByHand} titles not counted because they were marked as watched by hand.` (Einzahl: `1 title`) |

### Zahlen- und Datumsformate

- **Ganze Zahlen** (`movies`, `episodes`, `series`, `count`): mit Tausenderpunkt der Sprache, DE `1.234`, EN `1,234`.
- **Stunden (`hours`):** ab 10 auf ganze Stunden gerundet (`123.4` → `123`), darunter eine Nachkommastelle
  (DE `9,5`, EN `9.5`; `.0` weglassen). Ist `basis` nicht `journal`, steht davor DE `rund ` bzw. EN `about `
  – in der Kachel als kleine Zeile über der Zahl oder direkt davor (`rund 123`), im Startseiten-Hinweis im Text
  (`rund 123 Stunden`). Einzahl bei genau 1: `1 Stunde` / `1 hour`.
- **Dauer (`minutes`):** unter 60: DE `45 Min.` · EN `45 min`; sonst DE `3 Std. 30 Min.` · EN `3 h 30 min`;
  volle Stunden ohne Minuten: `3 Std.` / `3 h`.
- **Monatsname (`busiestMonth`):** ausgeschrieben in der Sprache der Oberfläche (`März` / `March`).
- **Datum (`firstItem.date`):** DE `2. Januar` · EN `January 2` (ohne Jahr).
- **`journalSince`:** DE `09.12.2026` · EN `Dec 9, 2026`.
- Einzahl/Mehrzahl immer beachten (`1 Film`, `1 Folge`, `1 Serie`, `in 1 Titel` kommt nicht vor – Besetzung beginnt bei 2).

### Fehlende Felder

- Fehlt ein Feld, **fällt genau sein Teil weg** – ohne Platzhalter, ohne „–“, die übrigen rücken auf.
- Kachel mit Wert 0 (z. B. `movies: 0`) wird nicht gezeigt; ebenso `series`, wenn `episodes` 0 ist.
- `topPeople` fehlt oder ist leer → Abschnitt 6 samt Überschrift weglassen. Ebenso bei leeren `topGenres`/`topItems`.
- Sind alle drei Zeilen von „Außerdem“ leer → Abschnitt samt Überschrift weglassen.
- Lässt sich ein Titel aus `topItems`/`firstItem` beim Server nicht mehr laden (gelöscht): Eintrag ohne Bild mit dem
  gelieferten Namen zeigen, ohne Sprung zur Detailseite.
- `basis` fehlt (sollte nicht vorkommen): wie `lastPlayed` behandeln.
- **`available: false`:** nur der Titel (`Dein Kinojahr {year}`) und ein Satz:
  DE `Für {year} gibt es noch zu wenig Gesehenes für einen Rückblick.` ·
  EN `There is not enough watched in {year} for a review yet.`
  Auf der Startseite erscheint dann nichts.
- Fehler beim Laden: DE `Der Rückblick konnte nicht geladen werden.` · EN `The review could not be loaded.`
