# Quallenkinoplugin für Jellyfin – Jellyfin 12

[![Lizenz: GPLv3](https://img.shields.io/badge/License-GPLv3-blue.svg)](https://www.gnu.org/licenses/gpl-3.0)
[![Tests](https://github.com/DrdotHouse2106/Quallenkino-Empfehlungen/actions/workflows/tests.yml/badge.svg)](https://github.com/DrdotHouse2106/Quallenkino-Empfehlungen/actions/workflows/tests.yml)

[![Spendier mir einen Kaffee](https://img.shields.io/badge/☕_Spendier_mir_einen_Kaffee-PayPal-0070ba?style=for-the-badge&logo=paypal&logoColor=white)](https://paypal.me/DrdotHouse)

Das **Quallenkinoplugin** (bis 12.27 „Local Recommendations“) erweitert Jellyfin um persönliche Empfehlungen – ausschließlich auf Basis des lokalen Wiedergabeverlaufs und der Metadaten-Ähnlichkeit, ohne Cloud-Dienste und ohne Tracking –, dazu Live-TV mit eigenem Fernsehprogramm-Anbieter, Erinnerungen, Aufnehmen, „Wer schaut?“ mit Profilbildern und eine Oberfläche im Quallenkino-Stil für Jellyfin Web. Die TV-App [Quallenkino](https://github.com/DrdotHouse2106/Jellyfin-TV-Client) nutzt dieselben Schnittstellen.

> [!NOTE]
> **Vorlage / Original:** Dieses Plugin basiert auf dem originalen Projekt **[rdpharr/jellyfin-plugin-localrecs](https://github.com/rdpharr/jellyfin-plugin-localrecs)** von Roger Pharr.
> Dieses Repository ist eine an **Jellyfin 12** angepasste und stark erweiterte Version davon, da das Original für Jellyfin 12 nicht mehr aktualisiert wird. Alle Rechte und der Dank für die eigentliche Entwicklung gehen an den ursprünglichen Autor.
>
> English version: [README.en.md](README.en.md)

> [!IMPORTANT]
> Ab Version **12.2.0** erscheinen die Empfehlungen als **eigene Zeilen auf der Startseite** statt als eigene Bibliotheken. Ab **12.48.0** zeichnet Quallenkino die Startseite selbst – **das Plugin „Home Screen Sections“ wird nicht mehr gebraucht** und kann deinstalliert werden. Die Empfehlungs-Bibliotheken älterer Versionen werden beim ersten Start automatisch entfernt. **Native Apps** (Android TV, Fire TV, Roku, Swiftfin auf iPhone/iPad/Apple TV) zeigen diese Zeilen nicht an. Für Android TV / Fire TV gibt es dafür die angepasste App [Jellyfin-TV-Client](https://github.com/DrdotHouse2106/Jellyfin-TV-Client), die die Empfehlungen über `GET /LocalRecs/Recommendations` lädt (ab Version 12.5.0).

## Funktionen

- **Personalisierung pro Benutzer** – Empfehlungen passend zum eigenen Wiedergabeverlauf
- **Inhaltsbasierte Filterung** – TF-IDF-Embeddings mit Kosinus-Ähnlichkeit
- **Zeitliche Ähnlichkeit** – Gruppierung nach Jahrzehnten
- **Zeilen auf der Startseite** – „Empfohlene Filme für dich“ und „Empfohlene Serien für dich“, für jeden Benutzer eigene
- **Echte Einträge** – es werden die Filme und Serien aus deinen Bibliotheken gezeigt: alle Infos, gemeinsamer „Gesehen“-Status, keine Duplikate bei „Weiterschauen“, keine zusätzlichen Bibliotheken
- **Live-TV** – das Plugin schreibt mit, welche Sendungen ihr live schaut (über alle Apps, auch TV-Apps), und zeigt die Zeile **„Heute im TV für dich“** mit passenden Sendungen aus dem Programm (EPG)
- **Eigener Fernsehprogramm-Anbieter „LocalRecs EPG“** – ersetzt den XMLTV-Anbieter von Jellyfin; Film oder Serie entscheiden Regel-Bausteine, Staffel und Folge bleiben erhalten, Aufnahmen landen richtig
- **Jellyfin Web im Quallenkino-Stil** (Browser, iOS- und Android-App) – Startseite mit allen Reihen, Detailansicht, Quallenkino-Player, Überspringen mit Countdown, aufgeräumte Kopfleiste und Profilmenü
- **„Wer schaut?“** – Profilauswahl beim Öffnen, Wechsel per Klick ohne PIN
- **Profilbilder** – Figur und Hintergrundfarbe wählen, der Server erzeugt das runde Bild
- **Live-TV-Erinnerungen** – Sendungen und Serien merken, Kalender-Abo (iCal) mit Erinnerung, QR-Code fürs Handy
- **Aufnehmen** – Sendung oder Serie direkt aus der Info-Ansicht aufnehmen
- **Welten wie bei Disney+** und **„Top 10 bei euch“** – für Apps wie Quallenkino und die Quallenkino-Startseite
- **Schnittstellen für TV-Apps** – alles auch für eigene Apps (Quallenkino für Android TV, Fire TV und webOS)
- **Ähnliche Titel von TMDB und Trakt** – öffentliche Ähnlichkeitslisten als Zusatzsignal, besonders bei wenig Sehverlauf; dazu persönliche Trakt-Empfehlungen für Benutzer mit Trakt-Konto
- **Verhalten** – mehrfach Gesehenes und Serienfortschritt zählen mehr, Tageszeit bestimmt die Reihenfolge, Suchen und geöffnete Titel wirken wochenlang nach (bis zu einem Jahr gespeichert, pro Benutzer abschaltbar)
- **„Dein Kinojahr“** – Jahresrückblick je Profil (Stunden, Filme, Folgen, Top-Titel, Genres, Besetzung), im Dezember und Januar auf der Startseite, sonst im Profilmenü; ehrlich benannt, woher die Zahlen kommen
- **Filmreihen für dich** – angefangene Reihen mit dem nächsten Teil, passende Reihen, alle Teile in der richtigen Reihenfolge
- **Passend zur Jahreszeit** – Weihnachtsfilme im Advent, Halloween, Silvester, Ostern
- **Zeitabhängige Zeilen** – „Läuft heute im TV – hier ohne Werbung“, „Neu diese Woche“, „Vor dem Kinostart: Hol die Reihe nach“, „Heute vor 25 Jahren“, „Vor einem Jahr hast du …“; abends rückt nach hinten, was vor der üblichen Schlafenszeit nicht mehr passt
- **Metadaten-Check** – zeigt pro Bibliothek, wie gut Filme und Serien beschrieben sind, listet Titel mit wenig oder zu wenig Metadaten und ruft für sie gezielt neu ab
- **Datenschutz** – alle Berechnungen laufen lokal auf deinem Server; nach außen gehen nur Titel-IDs (siehe „Ähnliche Titel“), persönliche Trakt-Empfehlungen nur nach Einschalten durch den Benutzer, Sicherungen der Einstellungen ohne Schlüssel

## Voraussetzungen

- **Jellyfin-Server:** 12.0 oder neuer (getestet mit 12.2)
- **.NET-Runtime:** 10.0 (ist in Jellyfin 12 enthalten)
- **Target ABI:** 12.0.0.0
- **Für die Startseite:** das Plugin **File Transformation** von IAmParadox27 (Repository `https://www.iamparadox.dev/jellyfin/plugins/manifest.json`). Home Screen Sections und Plugin Pages werden ab 12.48.0 nicht mehr gebraucht.
- **Clients:** Browser, Jellyfin-Desktop-App, die Android-App „Jellyfin“ und die iOS-App „Jellyfin Mobile“ (beide zeigen die Weboberfläche). Native Apps (Android TV, Fire TV, Roku, **Swiftfin** auf iPhone/iPad/Apple TV) zeigen die Zeilen nicht – dort bleibt die normale Startseite. Gegebenenfalls App neu starten bzw. Cache leeren.

Für Jellyfin 10.11.x bitte die Original-Version 0.6.1 verwenden.

**Name:** In Jellyfin heißt das Plugin **„Quallenkino“**, außerhalb (Repository, Suche) „Quallenkinoplugin für Jellyfin“. Frühere Namen: „Local Recommendations“ (bis 12.27), „Quallenkinoplugin für Jellyfin“ (12.28). Jellyfin legt Plugins in Ordnern `Name_Version` an und räumt alte Versionen nur bei gleichem Namen weg. Ab 12.29.0 entfernt das Plugin beim Start selbst ältere Ordner mit derselben Plugin-ID. Beim ersten Umstieg auf 12.29.0 nach dem Update **vor dem Neustart** den alten Ordner löschen (Dashboard → Plugins → alte Version deinstallieren bzw. `DELETE /Plugins/{id}/{version}`). Sonst laden beide Versionen, und alle `/LocalRecs`-Adressen melden einen Fehler 500, bis Jellyfin noch einmal neu gestartet ist. **Achtung bei Versionen vor 12.29.1:** Laufen zwei Versionen gleichzeitig, kann Jellyfin die Einstellungsdatei nicht lesen und überschreibt sie mit Standardwerten. Vorher `plugins/configurations/Jellyfin.Plugin.LocalRecs.xml` sichern. Ab 12.29.1 verhindert das Plugin das und legt vor jedem Speichern eine Sicherung an (`plugins/configurations/Jellyfin.Plugin.LocalRecs.sicherungen/`, die letzten 10). Ab 12.34.0 enthalten die Sicherungen **keine Schlüssel** (TMDB, Trakt-Client-Secret, fanart.tv; ältere Sicherungen werden beim Start bereinigt). Wiederherstellen per `GET /LocalRecs/Config/Backups` und `POST /LocalRecs/Config/Backups/{name}/Restore` (Admin) – dabei bleiben die aktuellen Schlüssel erhalten. Wer eine Sicherung von Hand zurückkopiert, trägt die Schlüssel danach neu ein.

**Versionsnummer:** Die Versionen dieses Forks sind an Jellyfin angelehnt (12.x). Jellyfin prüft nur, ob ein Plugin eine *mindestens* passende Server-Version verlangt. Durch die höhere Versionsnummer werden 10.11-Versionen des Originals auf Jellyfin 12 nie als Update angeboten.

**Umstieg vom Original:** Die Plugin-ID ist gleich geblieben. Ein installiertes Original wird daher direkt aktualisiert, die Einstellungen bleiben erhalten. Seine Empfehlungs-Bibliotheken werden durch die Zeilen auf der Startseite ersetzt und automatisch entfernt. Das Original-Repository kann danach aus den Plugin-Repositories entfernt werden.

## Installation

### Variante A: Über das Plugin-Repository

Das Plugin steht im gemeinsamen Plugin-Repository [DrdotHouse2106/Quallenkino-Plugins](https://github.com/DrdotHouse2106/Quallenkino-Plugins), das alle eigenen Quallenkino-Plugins bündelt.

1. Dashboard → Plugins → Repositories → Hinzufügen
   `https://raw.githubusercontent.com/DrdotHouse2106/Quallenkino-Plugins/main/manifest.json`
2. Dashboard → Plugins → Katalog → **„Quallenkino“** installieren (in Jellyfin heißt das Plugin kurz „Quallenkino“; bis 12.27 „Local Recommendations“, 12.28 „Quallenkinoplugin für Jellyfin“ – ein installiertes Plugin wird einfach aktualisiert, alte Ordner räumt es ab 12.29 beim Start selbst weg)
3. Jellyfin-Server neu starten

Hast du früher das Repository `https://raw.githubusercontent.com/DrdotHouse2106/Quallenkino-Empfehlungen/main/manifest.json` eingetragen, funktioniert es weiter. Trag aber besser nur noch das gemeinsame Repository oben ein, damit das Plugin nicht doppelt im Katalog auftaucht.

### Variante B: Manuell

1. Im Ordner [`release/`](release/) die neueste Datei `jellyfin-plugin-localrecs-v<Version>.zip` herunterladen (die aktuelle Version steht oben im [CHANGELOG](CHANGELOG.md)) und entpacken.
2. Die Datei `Jellyfin.Plugin.LocalRecs.dll` in einen Ordner `LocalRecs_<Version>` im Plugin-Verzeichnis legen (alten `LocalRecs_…`-Ordner vorher löschen), z. B.
   - Linux: `/var/lib/jellyfin/plugins/LocalRecs_<Version>/`
   - Docker: `/config/plugins/LocalRecs_<Version>/`
   - Windows: `%LOCALAPPDATA%\jellyfin\plugins\LocalRecs_<Version>\`
3. Jellyfin-Server neu starten.

## Einrichtung

1. **Plugin installieren:** Unter Dashboard → Plugins → Repositories das Repository `https://www.iamparadox.dev/jellyfin/plugins/manifest.json` hinzufügen und **File Transformation** installieren. Danach Jellyfin neu starten.
2. **Fertig.** Die erste Berechnung startet automatisch nach dem Serverstart. Danach aktualisiert die geplante Aufgabe „Empfehlungen aktualisieren“ (bis 12.25: „Refresh Local Recommendations“) die Empfehlungen täglich um 4 Uhr (oder sofort über Dashboard → Geplante Aufgaben).

In den Plugin-Einstellungen (Dashboard → Plugins → Quallenkino) siehst du im Reiter **„Startseite“**, ob alles verbunden ist, und kannst die Titel der Zeilen ändern. Die Reiter: **Startseite** (Status, Zeilen, Live-TV), **Einstellungen** (Empfehlungen, Jellyfin Web, Kalender, Welten), **Auswertung**, **Welten**, **Fernsehprogramm** (LocalRecs EPG) und **Aktionen**.

### Live-TV

- **Mitschreiben:** Jellyfin meldet beim Live-TV nur den Sender. Das Plugin schaut im EPG nach, welche Sendung gerade lief, und zählt die Minuten pro Sendung – bei allen Apps, auch den TV-Apps.
- **Senderwechsel (z. B. Fußball-Konferenz):** Jede Sendung bekommt ihre eigenen Minuten. Da alle Spiele „Fußball“ heißen bzw. das Genre „Sport“ haben, addieren sie sich beim Interesse. Wer samstags zwischen Sky 1 und Sky 2 springt, bekommt danach kommende Fußballspiele empfohlen.
- **Sportart-Erkennung:** Das Plugin erkennt die Sportart aus Genre, Titel und Episodentitel (z. B. „Fußball“, „1. Bundesliga“, „Bundesliga 26/27“, „Handball: Bundesliga“). Sportsendungen werden nur bei gleicher Sportart empfohlen – wer Fußball schaut, bekommt alle Fußballspiele (Sky, DAZN, Sportdigital …), aber kein Handball, Golf oder Tennis. Mehrere Spiele gleichzeitig werden einzeln angezeigt.
- **Stammsendungen:** Wird eine Sendung an mindestens 3 verschiedenen Tagen live geschaut (z. B. „Die Sendung mit der Maus“), gilt sie als Stammsendung. Sie steht immer in der Zeile – auch wenn sie erst in einigen Tagen läuft (bis 7 Tage im Voraus).
- **Sendezeit auf der Karte:** Erste Zeile Titel (bei Serien mit Episode, z. B. „The Rookie: Leben und Tod“, bei Sport die Paarung), zweite Zeile immer Zeit und Sender, z. B. „Heute 20:15 · ZDF“, „Morgen 09:10 · RTL“ oder „Läuft bis 15:00 · ARTE“ (Zeitzone einstellbar, Standard Europe/Berlin). Die Zeile ist chronologisch sortiert und zeigt höchstens ein Drittel aus demselben Genre.
- **Erfassung unabhängig von der App:** Zusätzlich zu den Wiedergabe-Meldungen schaut das Plugin jede Minute nach, wer gerade Live-TV schaut – das funktioniert auch mit Apps, die keinen Fortschritt melden.
- **Zappen** (kürzer als 3 Minuten) wird ignoriert. **Nachrichten, News und Wetter** werden ignoriert, weil sie oft nur nebenbei laufen (einstellbar).
- **„Heute im TV für dich“:** Sendungen der nächsten 24 Stunden (einstellbar), die zu Live-TV-Verlauf und Bibliothek passen. Läuft eine Serie, die du in der Bibliothek schaust, steht sie weit vorne. Jede Sendung erscheint nur einmal (nächster Termin).
- **Bibliothek:** Wurde ein Titel insgesamt mindestens 15 Minuten live geschaut und gibt es ihn auch in der Bibliothek, zählt er dort als gesehen und beeinflusst die Film- und Serien-Empfehlungen.
- **Darsteller aus der XMLTV-Datei (optional):** Jellyfin speichert für Live-TV-Sendungen keine Darsteller. Im Reiter **„Startseite“** unter **„XMLTV-Quelle für Darsteller“** lässt sich eine XMLTV-Datei angeben (Pfad im Jellyfin-Container oder URL, `.xml` oder `.xml.gz`). Das Plugin liest daraus Darsteller (bis 10), Regie, Produktionsjahr und Land und ordnet sie über Startzeit und Titel den Sendungen zu (die Senderkennungen dürfen abweichen; ab 12.17.0 darf die Startzeit bis zu 15 Minuten abweichen – bei mehreren Treffern gewinnt der gleiche Sender, dann die nächste Startzeit). Dann zählen Lieblingsschauspieler aus Live-TV **und** aus den gesehenen Filmen der Bibliothek für „Heute im TV für dich“. Die Datei wird bei Änderungen bzw. alle 6 Stunden neu gelesen; ist sie fehlerhaft, bleibt der letzte Stand erhalten. Ab 12.40.0 werden höchstens 250 MB (entpackt) gelesen, größere Dateien werden abgelehnt. Bei Docker den Ordner read-only einbinden, z. B. `/pfad/zum/epg:/epg-source:ro`, und `/epg-source/epg.xml.gz` eintragen. Mit dem eigenen Fernsehprogramm-Anbieter (siehe unten) ist es meist dieselbe Datei. Ein Hilfsskript, das den deutschen EPG von epgshare01 um Bundesliga-Paarungen ergänzt, liegt unter [`extras/epg-enrich`](extras/epg-enrich/).
- **Fehlersuche:** Im Reiter **„Startseite“** stehen die Wiedergabe-Meldungen seit dem Serverstart (davon Live-TV) und eine Liste der zuletzt gesehenen Wiedergaben mit Benutzer, App, Typ und Titel. Bleibt „davon Live-TV“ bei 0, obwohl Live-TV läuft, sieht man dort, als was die App die Wiedergabe meldet. Fehlt im Programmführer die laufende Sendung, wird das ebenfalls angezeigt.
- Gespeichert wird lokal in `plugins/LocalRecs/livetv-history.json`. Einträge werden nach 180 Tagen gelöscht – einstellbar bis 3650 Tage (10 Jahre). Wie stark ältere Einträge zählen, bestimmt die „Halbwertszeit des Sehverlaufs“ (Standard 365 Tage, einstellbar bis 3650).

### Bewertung

Filme und Serien mit einer Community-Bewertung unter **5.0** werden nicht empfohlen (Titel ohne Bewertung bleiben drin; einstellbar unter „Mindestbewertung“, 0 = aus). Außerdem rücken gut bewertete Titel bei ähnlicher Passung nach vorne („Gewicht der Bewertung“, Standard 0.15). Die Bewertungsnähe zieht ab 12.66.0 nur noch Titel herunter, die schlechter bewertet sind als der eigene Schnitt – besser bewertete verlieren nichts.

### Abwechslung und Lernen aus dem Verhalten (ab 12.8.0)

- **Ignorierte Empfehlungen:** Steht ein Titel länger als 14 Tage in der Zeile, ohne geschaut zu werden, rutscht er nach und nach nach hinten (2 % pro Tag, höchstens auf die Hälfte). So bleibt die Zeile frisch. Einstellbar unter „Ignorierte Empfehlungen abwerten nach“, 0 = aus.
- **Rotation (ab 12.62.0):** Stand ein Titel so lange (Standard 14 Tage) ununterbrochen in der Zeile, ohne geschaut zu werden, macht er danach für 35 Tage Platz für andere („Danach zurückstellen für“, 0 = aus). Geklickt und geschaut wird fast immer in den ersten Tagen; so wechseln die Vorschläge spürbar.
- **Angefangen und gleich abgebrochen (ab 12.62.0):** Jellyfin speichert unter 5 % Laufzeit keine Position, ein kurz gestarteter Film gilt sonst als „nie gesehen“. Hat ein Film Wiedergaben, aber keinen Fortschritt und ist nicht gesehen, wird er 28 Tage nicht vorgeschlagen, ab drei solchen Starts unabhängig vom letzten Start (ab 12.62.1; auch nicht als „Nächster Teil“ einer Filmreihe) („Angefangen und gleich abgebrochen: nicht vorschlagen für“, 0 = aus). Er zählt dabei weder als Interesse noch als Abneigung – mehrere solche Starts deuten eher auf ein technisches Problem (z. B. kein Ton am Fernseher) hin; im Log steht dann „Mehrfach gestartet ohne Fortschritt“.
- **Abgebrochene Filme:** Wird ein Film vor einem Viertel der Laufzeit beendet und drei Tage lang nicht weitergeschaut, zählt das als leises „Gefällt mir nicht“: Ähnliche Titel werden etwas seltener empfohlen (halb so stark wie ein echtes „Gefällt mir nicht“).
- **Mehr Abwechslung:** Höchstens ein Drittel der Film- bzw. Serienzeile stammt aus demselben Genre, der Rest wird mit den nächstbesten Titeln aufgefüllt. Ab 12.66.0 zählen alle Genres eines Titels: das erste voll, jedes weitere halb.
- **Filmreihen (ab 12.9.0):** Wurde ein Teil einer Jellyfin-Sammlung gesehen (z. B. „Harry Potter“), steht der nächste ungesehene Teil vorne in der Filmzeile – höchstens ein Viertel der Zeile, Mindestbewertung gilt weiterhin. Abschaltbar unter „Filmreihen: nächsten Teil vorziehen“.
- **Begründung (ab 12.9.0):** Über dem Titel steht auf der Startseite, warum etwas empfohlen wird, z. B. „Weil du „Frieren“ geschaut hast“ (ähnlichster gesehener Titel) oder „Nächster Teil nach „Harry Potter 1““. Ab 12.62.0 nennt eine Zeile denselben gesehenen Titel höchstens dreimal, danach den nächstähnlichen. Abschaltbar unter „Begründung auf den Karten anzeigen“. Apps holen die Begründungen über `GET /LocalRecs/Recommendations/Reasons` (Zuordnung Element-ID → Text).
- **„Weniger davon“ (ab 12.58.0):** Sendungen in „Heute im TV für dich“ lassen sich je Benutzer markieren: **seltener** (Sendung bzw. Serie deutlich abgewertet, Faktor 0,3, und keine Stammsendung mehr), **nie mehr** (ausgeblendet, samt aller Folgen der Serie) oder **Genre seltener** (leicht abgewertet, Faktor 0,6). Es wirkt bei der nächsten Abfrage, ohne auf die nächtliche Neuberechnung zu warten, und lässt sich zurücknehmen. Im Web-Modul über **„Weniger davon“** im Detailfenster einer Sendung und in der Vorschaukarte. Gespeichert in `plugins/LocalRecs/livetv-weniger.json`. API (Benutzer aus dem Token; ein Administrator mit `userId` darf nur lesen, Server-API-Schlüssel mit `userId` auch schreiben):
  - `GET /LocalRecs/LiveTv/Feedback` → `[ { "Kind": "weniger" | "nie" | "genre_weniger", "Key", "Title" | "Genre", "At" } ]`, neueste zuerst
  - `POST /LocalRecs/LiveTv/Feedback` mit `{ "ProgramId" | "SeriesId" | "Title", "Genre"?, "Art": "weniger" | "genre_weniger" | "nie" }` (statt `Art` geht auch `Kind`). Die Sendung wird über ihren Serien- bzw. Sendungsnamen erkannt (gilt also für alle Ausstrahlungen und Folgen). Bei `genre_weniger` zählt `Genre`, sonst das erste echte Genre der Sendung (ohne Kategorien wie „Series“, „Movie“). Antwort: der gespeicherte Eintrag; 400 bei unbekannter Art oder ohne Sendung/Genre.
  - `DELETE /LocalRecs/LiveTv/Feedback?programId=…` (oder `seriesId`, `title`) nimmt die Markierung einer Sendung zurück, `?genre=…` die eines Genres, `?key=…` (ab 12.58.1) jede Markierung über ihren `Key` aus der Liste; 204, oder 404 wenn nichts markiert war.
- **Keine gesehenen Folgen im TV:** „Heute im TV für dich“ schlägt keine Folge vor, die schon live oder in der Bibliothek geschaut wurde (Abgleich über Sendung und Episodentitel). Läuft danach eine neue Folge, erscheint diese.

### Verhalten: wie stark, wann, wonach gesucht (ab 12.36.0)

Neben „gesehen“, Daumen und Favoriten wertet das Plugin aus – alles lokal auf dem Server:

- **Wie weit geschaut, wie oft:** Ein zweimal gesehener Film zählt 1,25-fach, ab viermal 1,75-fach. Ein angefangener Film (mindestens ein Viertel, nicht abgebrochen) zählt als schwaches Interesse (0,43–0,75). Serien zählen nach dem Anteil gesehener Folgen: kaum angefangen 0,6, ganz gesehen 1,4.
- **Tageszeit:** Aus den Wiedergabezeiten (Filme, Folgen, Live-TV) entsteht ein Profil, was jemand morgens (5–11 Uhr), tagsüber (11–17), abends (17–22) und nachts schaut. Die Empfehlungszeilen Filme/Serien/Live-TV der Quallenkino-Startseite stehen in der passenden Reihenfolge, Titel mit tageszeit-typischen Genres rücken etwas nach vorne („Gewicht der Tageszeit“, 0.15). Wirkt ab 15 Wiedergaben in der jeweiligen Tageszeit; die Uhrzeit kommt aus der Zeitzone des Browsers (`utcOffsetMinutes`), ohne Angabe die des Servers.
- **Suchen und geöffnete Titel:** Was jemand in Jellyfin sucht (nach einer Tipp-Pause) und welche Detailseiten er öffnet, gilt als Interesse. Ähnliche Titel (Genres, Stichwörter) rücken nach vorne („Gewicht von Suchen und angesehenen Titeln“, 0.35; nach der „Nachwirkung“ von 30 Tagen zählt ein Eintrag noch ein Drittel, wiederholtes Interesse am selben Titel addiert sich), mit Begründung **„Weil du nach „…“ gesucht hast“** bzw. **„Weil du dir „…“ angesehen hast“**. Gespeichert in `plugins/LocalRecs/verhalten.json`: Suchbegriff mit den passenden Titeln bzw. Titel-ID, jeweils mit Zeit – standardmäßig 365 Tage und höchstens 1000 Einträge je Art (einstellbar: „Speicherdauer in Tagen“ 7–1095, „Einträge je Benutzer“ 50–5000).
- **Welche Suchen zählen (ab 12.53.0):** Nur abgeschlossene Suchen – danach wurde innerhalb von 30 Minuten ein gefundener Titel geöffnet oder abgespielt. Zwischenstände beim Tippen („Dea“, „Deadp“) ersetzen einander, nicht abgeschlossene Suchen werden nach einer Stunde verworfen. Füllwörter (the, der, die, das, a, und, of …) und Begriffe ohne ein Wort von mindestens 3 Zeichen sind keine Suche. Titel zählen nur, wenn ihr Name den Begriff wirklich enthält. Der Grund „Weil du nach … gesucht hast“ steht nur am gefundenen Titel selbst, nicht an ähnlichen. Gilt für alle Apps, sie müssen nichts ändern. Unter „Was Quallenkino sich merkt“ erscheinen nur abgeschlossene Suchen.
- **Für jeden einsehbar und abschaltbar:** Im Profilmenü **„Was Quallenkino sich merkt“** steht, was gemerkt ist und wie die Tageszeit gerade wirkt; dort lässt sich das Merken abschalten (löscht alles) oder alles löschen. Der Admin schaltet beides in den Einstellungen ab („Verhalten: Tageszeit, Suchen, angesehene Titel“).
- Wirkung beim Abruf: Die nächtlich berechneten Empfehlungen werden beim Laden der Startseite bzw. von `GET /LocalRecs/Recommendations` leicht umsortiert – Suchen wirken also sofort.
- Schnittstelle (für den angemeldeten Benutzer): `POST /LocalRecs/Behavior/Search {Term}`, `POST /LocalRecs/Behavior/View {ItemId}`, `GET /LocalRecs/Behavior/Daypart?utcOffsetMinutes=`, `GET/POST/DELETE /LocalRecs/Behavior/Me`; `GET /LocalRecs/Recommendations` nimmt `utcOffsetMinutes`.

Nicht ausgewertet: wohin jemand scrollt oder wie lange er auf einer Kachel verweilt, welches Gerät, Vorschaubilder – und nichts davon verlässt den Server.

### Ähnliche Titel von TMDB und Trakt (ab 12.33.0)

Die eigene Ähnlichkeit (Genres, Darsteller, Regie, Stichwörter) kennt nur, was in den Metadaten steht. Dazu kommen jetzt öffentliche Listen, die auf dem Verhalten vieler Menschen beruhen:

- **TMDB „Empfehlungen“ und „Ähnlich“** je Film/Serie, optional **Trakt „Related“**. Titel der eigenen Bibliothek, die dort als ähnlich zu gesehenen oder gemochten Titeln genannt werden, bekommen einen Bonus („Gewicht der ähnlichen Titel“, Standard 0.25). Begründung auf der Karte: **„Ähnlich wie „…““**.
- **Wenig Sehverlauf:** Wer weniger als die Mindestzahl gesehen hat, bekam bisher nur gut bewertete Titel. Jetzt zählt der Bonus dort doppelt – schon zwei, drei gesehene Titel ergeben passende Vorschläge.
- **Datenschutz:** Gesendet wird nur die TMDB- bzw. IMDb-ID eines Titels – keine Benutzer, kein Sehverlauf, keine Pfade. Abgefragt wird nach und nach **der ganze Bestand** (gesehene Titel zuerst), sodass die Anfragen den Bestand abbilden und nicht, was geschaut wurde. Zwischenspeicher 7 Tage (`plugins/LocalRecs/aehnliche-titel.json`), höchstens 400 Titel je Lauf. Ab 12.40.0 laufen bis zu 4 Titel gleichzeitig, mit Mindestabstand je Quelle (TMDB 100 ms, Trakt 400 ms, deutlich unter deren Grenzen).
- **Schlüssel:** Ohne Eintrag nutzt das Plugin den TMDB-Schlüssel aus Jellyfins TMDb-Einstellungen bzw. – wenn dort keiner steht – **Jellyfins eingebauten Schlüssel**. Welcher gerade genutzt wird, steht in den Einstellungen unter dem Schlüsselfeld; abschaltbar mit „Ohne eigenen Schlüssel den von Jellyfin mitbenutzen“. Ein eigener Schlüssel (v3 oder v4-Lese-Token) geht unter „Eigener TMDB-Schlüssel“. Trakt „Related“ braucht eine eigene Trakt-App (Client-ID). Ohne Schlüssel oder bei Fehlern bleibt es still weg – die eigenen Empfehlungen laufen immer.

**Persönliche Trakt-Empfehlungen:** Für Benutzer mit Trakt-Konto, **die es selbst einschalten** (Standard aus, ab 12.34.0), fließen zusätzlich deren persönliche Empfehlungen bei Trakt ein (`/recommendations/movies` und `/shows`, nur Titel der eigenen Bibliothek, „Gewicht der persönlichen Trakt-Empfehlungen“, Standard 0.5). Begründung: **„Für dich bei Trakt empfohlen“**.

- **Zugang:** Bevorzugt eine eigene Verbindung – im Profilmenü **„Trakt-Empfehlungen“ → „Mit Trakt verbinden“**, Code auf trakt.tv/activate eingeben. Dafür hinterlegt der Admin eine eigene Trakt-App (Client-ID und Client-Secret, Redirect-URI `urn:ietf:wg:oauth:2.0:oob`). Ohne eigene Verbindung nutzt das Plugin – **nur lesend** – die Verknüpfung im [Trakt-Plugin](https://github.com/jellyfin/jellyfin-plugin-trakt) (`Trakt.xml`); dessen Zugang wird nie erneuert oder zurückgeschrieben.
- **Pro Benutzer** im selben Dialog ein- und abschaltbar, Standard aus. Erst nach dem Einschalten liest das Plugin die Verknüpfung des Trakt-Plugins. Abgerufen wird nur die Empfehlungsliste, alle 12 Stunden; es wird nichts an Trakt gesendet. Das Scrobbeln macht weiter das Trakt-Plugin.
- Eigene Zugänge liegen in `plugins/LocalRecs/trakt-konten.json` auf dem Server (ab 12.40.0 nur für den Jellyfin-Benutzer lesbar, Rechte 600) und gehen nie an den Browser. „Verbindung trennen“ widerruft den Zugang bei Trakt.
- Schnittstelle (für den angemeldeten Benutzer): `GET/POST /LocalRecs/Trakt/Me`, `POST/DELETE /LocalRecs/Trakt/Me/Login`.

Ausblick: Ein Konzept für freiwillig geteilte Sehverläufe (gemeinsame Empfehlungen über mehrere Server) steht in [docs/konzept-gemeinsame-empfehlungen.md](docs/konzept-gemeinsame-empfehlungen.md) – noch nicht umgesetzt.

### Filmreihen für dich (ab 12.45.0)

Eigene Zeile für **Filmreihen** (TMDB-Sammlungen wie John Wick, Terminator oder Eberhofer), getrennt von den Welten. Welten bleiben Universen und Marken.

- **Welche Reihen:** nur Reihen mit mindestens zwei Teilen in den Bibliotheken des Benutzers, nur Teile, die er sehen darf (Bibliotheken, Altersfreigabe). Doppelte Fassungen zählen einmal. Komplett gesehene Reihen fallen weg.
- **Reihenfolge:**
  - zuerst **angefangene Reihen**, die zuletzt geschaute zuerst
  - danach nicht angefangene Reihen, die zum Geschmack passen: nach der Position eines Teils in den Film-Empfehlungen, sonst nach den meistgesehenen Genres
  - Reihen, die schon eine **Welt** bilden (z. B. James Bond, Harry Potter), kommen in jeder Gruppe zuletzt
- **Karte:** Hintergrundbild der Reihe (sonst des nächsten Teils), Name, Fortschrittsbalken, „x von y gesehen · Weiter mit Teil n“. Ein Klick zeigt alle vorhandenen Teile in Erscheinungsreihenfolge mit „Weiter mit Teil n“. Ab 12.58.2: Liegt der nächste Teil vor einem schon gesehenen (z. B. Teil 3 gesehen, Teil 1 nicht), heißt es „Teil 1 fehlt noch“ bzw. „Teil 1 nachholen“; die API meldet dann `NextIsGap: true` (in der Liste und in `/LocalRecs/MovieSeries/{id}`, dort jetzt auch mit `Reason`).
- **Detailansicht eines Films:** „Weitere Teile der Reihe“ mit allen Teilen, der aktuelle ist markiert.
- **Woher die Zuordnung kommt:**
  - die TMDB-Sammlung am Film („TmdbCollection“), falls Jellyfin sie kennt
  - Jellyfins eigene Sammlungen mit TMDB-ID (eigene Zusammenstellungen ohne TMDB-ID zählen nicht)
  - sonst die nächtliche Abfrage bei TMDB (`movie/{id}` → `belongs_to_collection`): höchstens 400 Filme je Lauf, 60 Tage zwischengespeichert (`plugins/LocalRecs/filmreihen.json`). Gesendet wird nur die TMDB-ID des Films. Der Name der Reihe kommt in der Metadatensprache des Servers.
- **Bilder:** Poster und Hintergrund der Reihe lädt der Server einmal von TMDB und speichert sie (`filmreihen-bilder/`). Die Geräte laden nichts direkt bei TMDB.
- **Einstellungen:** Reiter „Startseite“ → „Zeile ‚Filmreihen für dich‘ anzeigen“ und der Titel der Zeile.
- **Schnittstelle:**
  - `GET /LocalRecs/MovieSeries?limit=12` → `{ "Items": [{ "Id", "Name", "Total", "Watched", "Started", "NextIndex", "Reason", "InWorld", "HasPoster", "HasBackdrop", "Next": BaseItemDto, "PartIds": [...] }] }`
  - `GET /LocalRecs/MovieSeries/{id}` bzw. `/LocalRecs/MovieSeries/ByItem/{itemId}` → alle Teile als `Parts` (BaseItemDto, Erscheinungsreihenfolge), `NextIndex`, `Watched`, `Total`
  - `GET /LocalRecs/MovieSeries/{id}/Images/Poster` bzw. `/Backdrop` (ohne Anmeldung, nur für bekannte Reihen)
  - `/LocalRecs/Web/Config` meldet `"MovieSeries": true` und `"MovieSeriesTitle"`

### Passend zur Jahreszeit (ab 12.45.0)

Zur Weihnachtszeit eine Zeile „Weihnachtsfilme“, an Halloween „Halloween“ usw., auf der Quallenkino-Startseite oben (nach „Als Nächstes“).

| Zeitfenster | Zeile |
|---|---|
| 1. Advent bis 26.12. | Weihnachtsfilme |
| 27.12. bis 1.1. | Silvester |
| 15.10. bis 31.10. | Halloween |
| Karfreitag bis Ostermontag (nach Gauß berechnet) | Ostern |
| 7.2. bis 14.2. (nur wenn eingeschaltet) | Zum Valentinstag |

- **Erkennung:**
  - **TMDB-Stichwörter** der Filme und Serien (z. B. „christmas“, „santa claus“, „halloween“, „new year's eve“, „easter“). Sie werden nachts abgefragt: höchstens 400 Titel je Lauf, 180 Tage zwischengespeichert (`plugins/LocalRecs/jahreszeit-stichwoerter.json`). Gesendet wird nur die TMDB-ID.
  - **Gleichlautende Tags** in Jellyfin.
  - **Ganze Wörter im Titel** (z. B. „Weihnachten“, „Weihnachtsspecial“, „Christmas“, „Halloween“, „Silvester“). Teilwörter zählen nicht, „Adventure“ ist also kein Advent.
  - **Folgen und Specials** von Serien mit solchen Titeln, höchstens 3 je Serie.
- **Rechte:** Jeder Benutzer sieht nur Titel aus seinen Bibliotheken und innerhalb seiner Altersfreigabe. Titel aus einer Bibliothek, die ein Profil nicht sehen darf, erscheinen dort nie.
- **Reihenfolge:** Ungesehenes zuerst, Filme und Serien vor einzelnen Folgen, dann nach Geschmack (Position in den Empfehlungen) und Bewertung. Erst eine Folge je Serie, weitere Folgen derselben Serie (höchstens 3) dahinter. Höchstens 20 Titel. Die Zeile erscheint erst ab einer Mindestanzahl (Standard 4).
- **Specials (Staffel 0)** zählen ab 12.46.0 nur, wenn auch der Dateiname passt. Die Nummerierung von Specials weicht zwischen TVDB und TMDB oft ab, dann gehört der Titel in Jellyfin zu einer anderen Datei. Ein Dateiname ohne eigenen Titel (nur `S00E03`) gilt als passend.
- **Einstellungen:** Reiter „Startseite“ → „Passend zur Jahreszeit“ an/aus, Mindestanzahl, Valentinstag.
- **Schnittstelle:**
  - `GET /LocalRecs/Seasonal?utcOffsetMinutes=120` → `{ "Active", "Id", "Title", "Items": [...] }`
  - `?season=weihnachten` (bzw. `silvester`, `halloween`, `ostern`, `valentinstag`) zeigt eine Jahreszeit auch außerhalb ihres Fensters, z. B. zum Ausprobieren
  - `/LocalRecs/Web/Config` meldet `"Seasonal": true`

### Zeitabhängige Empfehlungen (ab 12.46.0)

**Wochentag und Restzeit am Abend.** Zusätzlich zur Tageszeit (ab 12.36.0) lernt Quallenkino pro Profil:

- **Wochentag:** Läuft unter der Woche abends weniger Langes (über 100 Minuten) als am Wochenende, rücken lange Filme unter der Woche nach hinten. Gelernt ab 10 Wiedergaben je Bereich. Vorher gilt: Freitag und Samstag abends darf es lang sein, an anderen Abenden eher kurz.
- **Schlafenszeit:** Aus dem Ende der letzten Wiedergabe je Abend (80. Perzentil, ab 5 Abenden, sonst 23:30). Ab 19 Uhr rückt nach hinten, was bis dahin nicht mehr passt. Das gilt für die Empfehlungszeilen und den Banner.
- **Startwerte für die Tageszeit:** Solange ein Profil zu wenig Wiedergaben in einer Tageszeit hat, kommen tagsüber Familie und Animation, nachts Horror und Thriller etwas nach vorne.
- **Einstellungen:** Reiter „Einstellungen“ → „Wochentag und Restzeit am Abend berücksichtigen“ und das Gewicht (Standard 0.3).

**Neue Zeilen** (Quallenkino-Startseite oben, nach „Passend zur Jahreszeit“; einzeln abschaltbar im Reiter „Startseite“ unter „Zeitabhängige Zeilen“):

| Zeile | Inhalt | Begründung auf der Karte |
|---|---|---|
| Läuft heute im TV – hier ohne Werbung | Filme und Serien, die heute (bis 2 Uhr nachts) noch im Live-TV laufen und in der Bibliothek liegen. Abgleich über IMDb, TMDB oder TVDB, sonst über Titel und Jahr. Nur für Profile mit Live-TV-Zugriff. | „Heute 20:15 auf ZDF – hier ohne Werbung“ |
| Neu diese Woche | Neu hinzugekommene ungesehene Filme und Serien mit neuen Folgen, nach Geschmack sortiert. Zeitraum 7–30 Tage (Standard 14). | „Neu seit 19.10.“, „3 neue Folgen“ |
| Vor dem Kinostart: Hol die Reihe nach | Kommt in den nächsten 4 Wochen ein neuer Teil einer Filmreihe ins Kino, steht hier der nächste ungesehene Teil, bei ganz gesehenen Reihen der letzte zum Auffrischen. Kinostart im Metadaten-Land des Servers (sonst Deutschland). | „„Teil 4“ ab 19.11. im Kino“ |
| Heute vor X Jahren | Filme und Serien, die heute vor 10, 20, 25, 30 … Jahren erschienen sind, höchstens 6. | „Heute vor 25 Jahren erschienen“ |
| Vor einem Jahr hast du … | Was das Profil vor 330 bis 400 Tagen gesehen hat; ohne „Daumen runter“ und ohne seitdem Wiederholtes. | „Vor einem Jahr gesehen – am 22.10.2025“ |

- **Rechte:** Alle Abfragen laufen im Namen des Benutzers. Jeder sieht nur Titel aus seinen Bibliotheken und innerhalb seiner Altersfreigabe.
- **Kinostart:** Die Teile der Filmreihen und ihre Starttermine werden wöchentlich nachts bei TMDB abgefragt (`collection/{id}`, `movie/{id}/release_dates`). Gesendet werden nur TMDB-IDs; ein TMDB-Schlüssel ist nötig.
- **Nicht dabei:** Geburtstage von Schauspielern (bräuchte für jeden Titel die Besetzung samt Geburtsdaten und wirkt schnell beliebig), Ereignisse wie Preisverleihungen oder Sportturniere, Schulferien und „Verlässt bald“.
- **Schnittstelle:**
  - `GET /LocalRecs/Moments?utcOffsetMinutes=120` → `{ "Rows": [ { "Key", "Title", "Items": [...], "Reasons": { "<ItemId>": "…" } } ] }`, nur eingeschaltete und nicht leere Zeilen in Anzeigereihenfolge
  - `Key`: `ontv`, `newthisweek`, `cinema`, `anniversary`, `yearago`; `?key=cinema` liefert nur diese Zeile
  - `/LocalRecs/Web/Config` meldet `"Moments": true`
  - Die Zeilen werden 10 Minuten zwischengespeichert.
  - Ab 12.51.0 trägt jede Antwort mit einer Titelliste `TotalRecordCount` (hier die Antwort und jede Zeile), damit Apps mit dem Jellyfin-SDK sie als Abfrageergebnis lesen können.

### Demnächst (ab 12.48.0)

Eine Zeile **„Demnächst“** mit neuen Folgen und bald erscheinenden Filmen, aus **Sonarr** und **Radarr**. Nur lesend: Quallenkino fragt nichts an und merkt nichts vor (auch nicht über Jellyseerr).

- **Folgen (Sonarr):** Kalender `/api/v3/calendar` der nächsten 14 Tage (einstellbar 1–60). Nur Serien, die in Jellyfin liegen (Abgleich über TVDB, TMDB, IMDb, sonst den Titel), und nur noch nicht heruntergeladene Folgen. Je Serie eine Karte mit der nächsten Folge.
- **Filme (Radarr):** vorgemerkte, noch nicht vorhandene Filme mit Kinostart, digitaler oder Disc-Veröffentlichung in den nächsten 30 Tagen (einstellbar 1–90); es zählt der früheste dieser Termine im Zeitraum. Bilder kommen über den Server aus Radarr.
- **Termin auf der Karte** (ab 12.49.0, Querformat auch auf dem Handy):

| Art (`ReleaseType`) | Wann | Text auf der Karte |
|---|---|---|
| `NewEpisode` | neue Folge einer laufenden Staffel | „Neue Folge am Fr. 24.10.“ |
| `SeasonPremiere` | Folge 1 einer Staffel ab Staffel 2 | „Staffelstart am …“ |
| `SeriesPremiere` | S01E01 | „Serienstart am …“ |
| `Cinema` | Kinostart (Radarr `inCinemas`) | „Kinostart am …“ |
| `Digital` | digitale Veröffentlichung | „Digital ab …“ |
| `Physical` | Disc | „Auf Disc ab …“ |

  Heute und morgen stehen als „heute“ bzw. „morgen“ da („Staffelstart morgen“, „Digital ab heute“).
- **Klick:** Bei Folgen eine Ansicht mit SxxEyy und Folgentitel, Tag, Uhrzeit und Sender (wenn Sonarr ihn kennt), Beschreibung, Hinweis auf weitere neue Folgen und dem Knopf **„Zur Serie“**. Bei Filmen Titel, Jahr, Termin und Beschreibung.
- **Reihenfolge:** nach Datum, das Nächste zuerst; am selben Tag Serien, die das Profil als Favorit hat oder in den letzten 90 Tagen geschaut hat, vorne. Höchstens 30 Einträge.
- **Rechte:** Serien nur aus den Bibliotheken des Profils. Filme nur, wenn der Radarr-Stammordner zu einer Filmbibliothek des Profils passt (gleicher Ordnername, z. B. `/movies/Kinder` ↔ `/data/Kinder`); passt er zu keiner Bibliothek, sehen ihn nur Profile mit allen Filmbibliotheken. Die Altersfreigabe aus Radarr wird wie bei Jellyfin-Titeln geprüft.
- **Einstellungen:** Reiter „Startseite“ → „Demnächst (Sonarr und Radarr)“: Adressen, API-Schlüssel (Sonarr/Radarr → Settings → General), Zeiträume und „Verbindung prüfen“. Die Schlüssel werden nur im Kopf `X-Api-Key` gesendet, nie protokolliert und nicht in Konfigurationssicherungen gespeichert. Die Kalender werden 30 Minuten zwischengespeichert.
- **Schnittstelle:**
  - `GET /LocalRecs/Upcoming?utcOffsetMinutes=120` → `{ "Items": [ { "Kind": "Episode"|"Movie", "ReleaseType", "Title", "Subtitle", "Date", "LocalDate", "Network", "EpisodeOverview", "Series": {…}, "SeasonNumber", "EpisodeNumber", "EpisodeTitle", "MoreEpisodes", "Movie": { "RadarrId", "TmdbId", "ImdbId", "Year", "Overview", "OfficialRating", "PosterUrl", "BackdropUrl" } } ] }`
  - Ab 12.52.2 zusätzlich bei Folgen `LocalTime` („15:30 Uhr MEZ“) und `NextAfter` { `SeasonNumber`, `EpisodeNumber`, `EpisodeTitle`, `Date`, `LocalDate`, `Text` } mit fertigem Text „Danach: S03E06 am So. 01.11.“
  - Optional `timeZone=Europe/Berlin` (IANA-Name): Dann stimmen Tage und Uhrzeiten auch über die Umstellung zwischen Sommer- und Winterzeit. Ohne `timeZone` gilt ein Versatz von +60/+120 Minuten als deutsche Zeit, andere Versätze fest.
  - `ReleaseType`: `NewEpisode`, `SeasonPremiere`, `SeriesPremiere`, `Cinema`, `Digital`, `Physical`; `Subtitle` ist der fertige Text für die Karte; `Date` in UTC (bei Folgen mit Uhrzeit, bei Filmen zählt nur der Tag), `LocalDate` der Tag (`yyyy-MM-dd`) in der Zeitzone der App
  - Felder ohne Wert fehlen im JSON
  - `PosterUrl`/`BackdropUrl` sind relativ zum Server (`LocalRecs/Upcoming/Movies/{id}/Images/Poster|Backdrop`, ohne Anmeldung, nur für Filme im aktuellen Kalender)
  - `GET /LocalRecs/Upcoming/Status` (nur Admins) prüft die Verbindung
  - `/LocalRecs/Web/Config` meldet `"Upcoming": true`

### Entdecken: Demnächst im Kino und Neu dieses Jahr (ab 12.54.0)

Drei Reihen aus TMDB, für Web und Apps gleich (Quallenkino-Startseite, Apps im Bereich „Entdecken“):

| Reihe (`Key`) | Inhalt | Text auf der Karte |
|---|---|---|
| „Demnächst im Kino“ (`cinema`) | deutsche Kinostarts der nächsten 8 Wochen (`movie/upcoming`, Region DE, Kinostart Typ 3, sonst 2), das Nächste zuerst | „Kinostart am Do. 05.11.“, „Kinostart morgen“ |
| „Neu dieses Jahr – Filme“ (`newmovies`) | Filme mit Erscheinungsjahr = aktuelles Jahr, deutscher Termin (Kino, sonst digital, Disc, TV); sortiert nach Beliebtheit und Nähe des Termins zu heute | „Erschienen am 12.09.“, „Erscheint am Fr. 18.12.“ |
| „Neu dieses Jahr – Serien“ (`newseries`) | Serien mit Start (erste Folge) in diesem Jahr, mit deutschen Streaming-Anbietern | „Gestartet am 03.03.“, „Startet morgen“ |

- **Je Titel:** deutscher Titel und Text, Genres, FSK (fehlt, wenn TMDB keine kennt), Laufzeit, Trailer (deutsch vor englisch, Trailer vor Teaser), deutsche Abo-Anbieter, höchstens 3 („Im Abo bei Netflix“; Varianten wie „… with Ads“ oder „… Amazon Channel“ unter dem Hauptnamen zusammengefasst, deutsche Schreibweise wie „Paramount+“, „Disney+“, „ADN“).
- **Auswahl „Neu dieses Jahr“ (ab 12.54.2):** nur Titel in lateinischer Schrift mit deutscher Übersetzung (Text oder eigener deutscher Titel). Erschienene brauchen mindestens 25 (Filme) bzw. 10 (Serien) Stimmen bei TMDB, noch nicht erschienene eine Mindestbeliebtheit – so fallen Nischen- und Direct-to-Video-Titel weg. Reihenfolge: Beliebtheit, gewichtet nach der Nähe des Termins zu heute. „Demnächst im Kino“ zeigt ebenfalls nur übersetzte Titel in lateinischer Schrift. Ab 12.54.3 stehen Filme aus „Demnächst im Kino“ nicht noch einmal in „Neu dieses Jahr – Filme“.
- **Schon in der Bibliothek:** `InLibrary` und `JellyfinId`; die Karte zeigt „· In der Bibliothek“ und öffnet die lokale Detailseite. Sonst öffnet sie eine Ansicht mit Termin, Eckdaten, Anbietern, Beschreibung und „Trailer ansehen“ (die Apps nutzen ihre Entdecken-Detailseite über `TmdbId`/`MediaType`).
- **Rechte:** Titel über der Altersfreigabe des Profils fehlen. Der Server liest nur, in Jellyseerr fragt er nie selbst etwas an.
- **Deutsche Trailer (ab 12.57.0):** Bevorzugt wird ein deutsch synchronisierter Trailer von TMDB (Sprache `de` oder „deutsch“/„german“ im Namen), dann ein untertitelter („[Subtitled]“, „OmU“), dann ein englischer. Hat TMDB keinen deutschen, sucht das Plugin bei **KinoCheck** (`api.kinocheck.de`, nur mit der TMDB-ID) einen deutschen Trailer (Trailer vor Teaser) und nimmt ihn stattdessen. Antworten werden 24 Stunden zwischengespeichert (auch „nicht gefunden“), Störungen 1 Stunde – so bleibt es weit unter dem Limit von KinoCheck (1000 Abrufe pro Tag ohne Schlüssel). KinoCheck speichert laut seinen Nutzungsbedingungen die IP-Adresse des abfragenden Servers 60 Tage. Abschaltbar im Reiter „Einstellungen“ („Entdecken: deutsche Trailer von KinoCheck“). Neue Felder `TrailerLanguage` (`de`, `OmU`, sonst z. B. `en`) und `TrailerSource` (`tmdb` oder `kinocheck`); das Web-Modul schreibt bei fremdsprachigen Trailern die Sprache an den Knopf („Trailer ansehen (EN)“). Die Apps müssen nichts ändern – `TrailerKey` zeigt schon auf den deutschen Trailer. Ab 12.57.1 spielt „Trailer ansehen“ im Web-Modul den YouTube-Trailer eingebettet im **Vollbild** mit Autoplay (über `youtube-nocookie.com`); Esc, Zurück oder das Verlassen des Vollbilds führen zurück in den Dialog. Auf dem iPhone füllt der Player das Fenster, YouTube selbst wechselt beim Abspielen ins Vollbild. Ab 12.57.2 erscheinen Untertitel nur bei fremdsprachigen Trailern (deutsch bzw. automatisch übersetzt); bei deutschem Ton und OmU (meist eingebrannt) bleiben sie aus. `TrailerLanguage` ist `OmU` nur bei erkennbar deutschen Untertiteln („OmU“, „German Sub“, „deutsche Untertitel“) – auch bei KinoCheck, dort wird eine synchronisierte Fassung vorgezogen. Fremde Untertitel oder Originalfassung („ENG SUB“, „English Subtitles“, „[Subtitled]“ ohne „German“, „OV“) gelten als fremdsprachig.
- **Anfragen (ab 12.56.0, Web-Modul):** Ist **Jellyfin Enhanced** mit Jellyseerr eingerichtet und der Benutzer dort verknüpft, zeigt die Ansicht eines Titels, der noch nicht in der Bibliothek ist, den Stand bei Jellyseerr („Schon angefragt“, „Teilweise vorhanden“, „Schon vorhanden“) und sonst **„Anfragen“** (Serien: „Serie anfragen“, bei teilweise vorhandenen „Fehlende Staffeln anfragen“). Das gilt in allen drei Reihen, auch für Kinostarts: Jellyseerr und Radarr überwachen den Film und laden ihn erst, wenn er digital erscheint – der Hinweis „Kommt nach dem Kinostart, sobald er digital verfügbar ist“ sagt das. Angefragt wird nur auf Knopfdruck, über `/JellyfinEnhanced/jellyseerr/request` mit den Rechten des Benutzers (wie in den TV-Apps). Ohne Jellyfin Enhanced oder ohne Verknüpfung gibt es den Knopf nicht.
- **Abruf:** Braucht einen TMDB-Schlüssel (eigener oder der von Jellyfin). Sprache und Land aus den Metadaten-Einstellungen des Servers (Standard de-DE). Etwa 90 Abfragen alle 6 Stunden, sonst aus dem Zwischenspeicher. Abschaltbar im Reiter „Startseite“.
- **Schnittstelle:** `GET /LocalRecs/Discover[?key=cinema]` → `{ "Rows": [ { "Key", "Title", "TotalRecordCount", "Items": [ { "TmdbId", "MediaType" ("movie"|"tv"), "Title", "OriginalTitle", "Year", "Overview", "PosterPath", "BackdropPath", "PosterUrl", "BackdropUrl", "ReleaseDate" (yyyy-MM-dd), "Released", "ReleaseText", "Genres", "OfficialRating", "RuntimeMinutes", "Providers", "TrailerKey" (YouTube), "TrailerName", "InLibrary", "JellyfinId", "Popularity" } ] } ], "TotalRecordCount" }`; nur nicht leere Reihen; `/LocalRecs/Web/Config` meldet `"Discover": true`.

### Kommende Folgen auf der Serienseite (ab 12.52.0)

Auf der Detailseite einer Serie steht oben unter den Eckdaten, was Sonarr als Nächstes kennt, zum Beispiel:

- „Neue Folge heute · 21:00 Uhr · Paramount+ · S02E05 Folgentitel“
- „Staffelstart morgen · …“, „Serienstart am …“
- „Nächste Folge am Fr. 31.10. · …“, dazu „+2 weitere bis 06.11.“, wenn in den 30 Tagen danach weitere Folgen kommen
- **„Neu: S02E05“**, wenn eine Folge heute erschienen und schon in der Bibliothek ist; sie ist in der Folgenliste mit **NEU** markiert.

Es zählt die nächste bekannte Folge ohne Zeitgrenze (auch Monate später); Specials nur, wenn sonst nichts kommt. Rechte wie bei „Demnächst“ (nur Serien, die das Profil sehen darf), nur lesend. Die Serienliste von Sonarr wird 6 Stunden, die Folgen einer Serie 30 Minuten zwischengespeichert.

**Schnittstelle:** `GET /LocalRecs/Upcoming/Series/{seriesId}?utcOffsetMinutes=120&timeZone=Europe/Berlin` (`timeZone` optional, ab 12.52.2; die Uhrzeit steht mit Zone im Text, z. B. „21:00 Uhr MEZ“, und in `Next.LocalTime`) → 204 ohne Inhalt, wenn Sonarr nicht eingerichtet ist, die Serie nicht kennt oder das Profil sie nicht sehen darf; sonst:

```
{ "Next": { "SeasonNumber", "EpisodeNumber", "EpisodeTitle", "EpisodeOverview", "Date" (UTC), "LocalDate", "ReleaseType", "Network" },
  "Text": "Neue Folge heute · 21:00 Uhr · Paramount+ · S02E05 Folgentitel",
  "MoreEpisodes": 2, "MoreUntil": "2026-11-06", "MoreText": "+2 weitere bis 06.11.",
  "NewToday": [ { "SeasonNumber", "EpisodeNumber", "EpisodeTitle", "Date", "LocalDate", "ReleaseType", "ItemId" } ],
  "NewText": "Neu: S02E05" }
```

`ReleaseType` wie bei „Demnächst“ (`NewEpisode`, `SeasonPremiere`, `SeriesPremiere`). `ItemId` ist die Jellyfin-ID der schon vorhandenen Folge (zum Markieren). Leere Texte bzw. fehlende Felder bedeuten: nichts anzuzeigen.

### Ohne Home Screen Sections (ab 12.48.0)

Quallenkino meldet sich nicht mehr bei Home Screen Sections an. Die Startseite zeichnet das Web-Modul selbst (über File Transformation), die Apps holen die Zeilen über die Schnittstellen unter `/LocalRecs`. Home Screen Sections kann deinstalliert werden; Quallenkino startet auch ohne es fehlerfrei.

- **„Jellyfin-Startseite anzeigen“** (früher „Klassische Startseite anzeigen“) unten auf der Quallenkino-Startseite zeigt Jellyfins eigene Startseite (Weiterschauen, Neu hinzugefügt …) ohne die Quallenkino-Zeilen. Zurück über „Startseite im Quallenkino-Stil anzeigen“. Die Wahl gilt pro Profil und Gerät.
- Die Titel der Empfehlungszeilen (Reiter „Startseite“) und der Schalter für „Heute im TV für dich“ gelten jetzt für die Quallenkino-Startseite (`/LocalRecs/Web/Config`: `MoviesTitle`, `SeriesTitle`, `LiveTvTitle`, `LiveTvRow`).
- Der Eintrag „Modular Home“ im Profilmenü kommt von Home Screen Sections und verschwindet mit ihm.
- **Seitenleiste:** Die Gruppe „Jellyfin Enhanced“ mit „Enhanced Panel“ wird ausgeblendet; das Panel bleibt über „Jellyfin Enhanced“ im Profilmenü erreichbar.

### Metadaten-Check (ab 12.38.0)

Empfehlungen sind nur so gut wie die Metadaten. Der Reiter **„Metadaten“** in den Plugin-Einstellungen prüft alle Filme und Serien auf Knopfdruck:

- **Je Bibliothek:** Anzahl der Titel, davon „zu wenig“ und „wenig“, und wie viele ohne Genres, TMDB/IMDb-ID, Stichwörter, Besetzung, Regie (nur Filme), Jahr, Bewertung, Beschreibung oder Bild sind. Ab 20 % ist der Wert orange markiert.
- **Zu wenig:** Genres oder die TMDB/IMDb-ID fehlen. Ohne Genres lässt sich ein Titel kaum einordnen, und ohne ID fehlen „Ähnlich wie …“ von TMDB und Trakt. **Wenig:** Stichwörter oder Besetzung fehlen oder mehreres Kleinere. Eine einzelne kleine Lücke, z. B. eine fehlende Bewertung, gilt nicht als lückenhaft.
- **Liste der lückenhaften Titel**, die mit den meisten Lücken zuerst (bis zu 500), filterbar und mit Link zur Detailseite.
- **„Neu abrufen“** für einen Titel oder für alle angezeigten (höchstens 200 auf einmal). Das startet den normalen Jellyfin-Abruf im Hintergrund: Vorhandene Metadaten und Bilder bleiben, nur Lücken werden gefüllt. Titel ohne ID erkennt Jellyfin oft nicht von selbst; die ordnest du in Jellyfin über **„Identifizieren“** zu.
- Schnittstelle (nur Admins): `GET /LocalRecs/Metadata/Check`, `POST /LocalRecs/Metadata/Refresh` mit `{"ItemIds": [...]}`.

### Leistung und Sichtbarkeit (ab 12.34.0)

- **Welten** (`GET /LocalRecs/Worlds`, `…/Recent`, `…/{id}/Items`): Was ein Benutzer sehen darf, kommt aus **einer** Bibliotheksabfrage und wird 15 Minuten zwischengespeichert – bei geänderten Freigaben (Bibliotheken, Altersfreigabe, Tags) sofort neu. „Zuletzt geschaut“ 5 Minuten. Die Welten-Zuordnung rechnet nach Ablauf des Zwischenspeichers nur eine Anfrage, die anderen warten darauf.
- **Top 10:** Die Rangliste wird serverweit je Typ und Zeitraum 10 Minuten zwischengespeichert; pro Benutzer bleibt nur der Sichtbarkeitsfilter.
- **Ähnliche Titel (TMDB/Trakt)** werden erst geholt, **nachdem** die Empfehlungen gespeichert sind – ein langer erster Abgleich verzögert sie nicht mehr.
- **Behoben:** Welten und Top 10 haben bis 12.33 Titel aus Bibliotheken gezeigt, die für den Benutzer gesperrt sind (Jellyfins `IsVisible` prüft nur Altersfreigabe und Tags, nicht die Bibliotheksfreigabe). Jetzt gilt überall die Freigabe des Benutzers.

### Auswertung

Das Plugin merkt sich, was es wem empfohlen hat, und zählt, was davon danach geschaut wurde (Filme und Serien ab 10 Minuten oder bis zum Ende, Live-TV ab der Mindestdauer). Im Reiter **Auswertung** stehen pro Bereich Anzahl der Empfehlungen, Treffer, Trefferquote und die durchschnittliche Zeit bis zum Anschauen, dazu die zuletzt geschauten Empfehlungen. Die Daten liegen in `plugins/LocalRecs/feedback.json` und lassen sich im Reiter mit **„Auswertung herunterladen (JSON)“** speichern oder über `GET /LocalRecs/Evaluation?days=30` (Admin) abrufen – z. B. um die Empfehlungen gezielt weiterzuentwickeln.

Ab 12.62.0 merkt sich die Auswertung zu jedem Film und jeder Serie eine feste Referenz (TMDB-ID, sonst IMDb-ID, sonst Titel und Jahr). Bekommt ein Titel in Jellyfin eine neue ID – etwa nach dem Austausch oder Umwandeln der Datei (Tdarr, HEVC) und Neueinlesen –, laufen „schon empfohlen seit“ und Treffer unter der neuen ID weiter, statt dass er wieder als neu gilt. Ab 12.62.1 räumt jeder Lauf von „Empfehlungen aktualisieren“ die vorhandenen Einträge auf: Referenzen werden ergänzt, doppelte Einträge und Einträge unter nicht mehr vorhandenen Item-IDs gehen im aktuellen Eintrag desselben Titels auf – nur wenn es genau einen aktuellen Titel dieses Namens gibt, damit Neuverfilmungen getrennt bleiben.

### Startseite im Quallenkino-Stil für Jellyfin Web (ab 12.18.0)

Im Browser und in den Jellyfin-Apps für iOS und Android kann die Startseite wie in der TV-App Quallenkino aussehen, mit all ihren Reihen. Voraussetzung ist das Plugin **File Transformation** (Repository `https://www.iamparadox.dev/jellyfin/plugins/manifest.json`). Einschalten im Reiter **„Einstellungen“**, Abschnitt **Jellyfin Web**: **„Startseite im Quallenkino-Stil“**, die Farben separat über **„Quallenkino-Farben“**.

- **Großer Infobereich** mit Hintergrundbild, Logo, Begründung und den Knöpfen „Abspielen“ und „Weitere Infos“. Ab 12.41.0 kommt der Titel aus dem **Banner des Tages** (siehe Schnittstelle): täglich neu, je geöffnetem Tab einer von fünf. Ab 12.42.0 mischt der Banner Neues mit **Weiterschauen** (angefangene Serien, neue Folgen, angefangene Filme). Der Knopf **„Später“** nimmt einen Titel für drei Wochen aus dem Banner; in den Empfehlungen bleibt er, und als Ablehnung zählt das nicht. Zurückholen geht unter „Was Quallenkino sich merkt“. Hat der Titel einen lokalen Trailer, läuft er nach kurzer Zeit im Hintergrund – immer stumm, auf dem PC mit Ton-Knopf. Die Kopfleiste ist über dem Bild durchsichtig und wird beim Scrollen dunkel.
- **Banner auf dem Handy (ab 12.50.0):** Die Hochformat-Karte zeigt das textlose Hintergrundbild, auf Hochformat beschnitten, mit Logo bzw. Titel darüber. Nur ohne Hintergrundbild kommt das Poster, dann ohne Logo und Titel, weil der Titel auf Postern fast immer schon steht.
- **Reihen:** Weiterschauen, Als Nächstes, Empfohlene Filme und Serien (mit Begründung), Heute im TV für dich, Top 10 (große Ziffern), Welten (Kachel öffnet die Welten-Seite mit Filter und Sortierung), Jetzt im TV, „Neu in …“ je Bibliothek, Genre-Reihen und Bibliotheken. Alles wird gleichzeitig geladen; die letzte Startseite erscheint sofort aus dem Speicher des Browsers und wird im Hintergrund Reihe für Reihe aktualisiert.
- **PC:** Pfeile am Rand jeder Reihe, beim Überfahren eine Vorschau-Karte (Abspielen, Meine Liste, Gefällt mir, Weitere Infos; bei künftigen Sendungen zusätzlich Glocke und Aufnahme-Knopf). „Weitere Infos“ öffnet ein Fenster mit Folgen je Staffel, ähnlichen Titeln und Besetzung statt einer neuen Seite – bei Sendungen auch, wenn sie gerade laufen.
- **Handy** wie eine Streaming-App: Infobereich als Karte mit Poster, Logo und Genres, „Abspielen“ und „Meine Liste“, Chips „Serien“, „Filme“, „Meine Liste“, Hochformat-Poster, Welten als Kreise und eine Tab-Leiste unten (Startseite, Suche, Live-TV, Meine Liste, Mehr).
- **Kopfleiste aufgeräumt** (ab 12.18.2): links Logo, Startseite, Serien, Filme, Live-TV, Meine Liste und „Bibliotheken ▾“, rechts nur Cast, Suche und Profil (Handy: Menü, Suche, Profil). In der iOS-App entfällt die eigene Tab-Leiste, weil die App schon eine hat.
- **Profilmenü im Quallenkino-Stil** (ab 12.23.0, ab 12.47.0 aufgeräumt):
  - Direkt sichtbar: „Profil wechseln“, „Zufälliger Titel“ (Jellyfin Enhanced) und weggeräumte Knöpfe anderer Plugins.
  - **„Quallenkino“** zum Aufklappen: „Profilbild wählen“, „Trakt-Empfehlungen“, „Was Quallenkino sich merkt“, „Dein Kinojahr“ (ab 12.66.0), „Erinnerungen im Kalender“, ggf. „Quallenkino-Player einschalten“ und – nur bei eingeschalteter Diagnose – „Diagnose senden“. Wo diese Doku „im Profilmenü“ sagt, liegt der Eintrag hier.
  - **„Mehr …“** zum Aufklappen: selten gebrauchte Jellyfin-Funktionen (Synchronwiedergabe, Auf Gerät wiedergeben, Quick Connect). Sie funktionieren unverändert, Jellyfins eigener Eintrag wird nur versteckt.
  - Danach die Einträge von Jellyfin, „Abmelden“ mit Symbol abgesetzt ganz unten.
  - Gruppen mit nur einem Eintrag werden nicht aufgeklappt, der Eintrag steht dann direkt da.
- **Überspringen wie in Quallenkino** (ab 12.18.4): Bei Intro, Abspann, Rückblick oder Vorschau (Media Segments, z. B. von Intro Skipper) erscheint im Player „Intro überspringen“ mit Fortschrittsbalken; nach 5 Sekunden wird automatisch gesprungen. Abbrechen mit ×, Esc oder Zurück. Der Player bekommt mit den Quallenkino-Farben den Quallenkino-Look.
- **Detailseite** (ab 12.18.5, Folgen und Staffeln ab 12.18.7): Filme, Serien, Folgen und Staffeln zeigen auch über Bibliothek oder Suche die Quallenkino-Ansicht (Staffeln und Folgen, ähnliche Titel, Besetzung). Die Knöpfe von Jellyfin (Gesehen, Trailer, Download, ⋮ mit Löschen, Bearbeiten, Zur Sammlung hinzufügen …) stehen ab 12.18.6 direkt im neuen Design. „Alle Optionen“ führt bei Filmen und Serien zur Jellyfin-Detailseite mit Versionen und Ton/Untertitel. Bei Sendungen stehen ab 12.25.0 Merken, Serie merken, Aufnehmen, Serie aufnehmen und „Sender einschalten“ direkt in der Ansicht – die alte Programmseite wird nicht mehr gebraucht.
- **Quallenkino-Player (ab 12.19.0, ab 12.29.0 standardmäßig für alle)** – Schalter „Quallenkino-Player für alle Benutzer“ im Reiter „Einstellungen“ (aus = nur die dort ausgewählten Benutzer), im Browser und in den Jellyfin-Apps für iOS und Android (ab 12.31.2 steuert er Jellyfins Player direkt, auch in der iOS-App): eigene Steuerleiste (Zurück und Titel oben, große Play/Pause- und ±10-Sekunden-Knöpfe, Zeitleiste mit Vorschaubildern, Ton & Untertitel in einem Menü, Folgenliste, Geschwindigkeit, Vollbild, ⋮ für Qualität, Kapitel, Bild in Bild). Abgespielt wird weiter von Jellyfin. Live-TV ohne Spulen, mit Senderwechsel; auf dem Handy Doppeltipp links/rechts = ±10 s. Unter ⋮ „Klassischer Player“ (pro Gerät), zurück über „Quallenkino-Player einschalten“ im Profilmenü.
- „Abspielen“ startet die Wiedergabe im selben Browser bzw. in derselben App. Ganz unten auf der Startseite kann jeder Benutzer zur klassischen Ansicht zurückwechseln.
- **Diagnose (ab 12.30.0)** – Schalter „Diagnose: Fehler der Weboberfläche ins Serverlog schreiben“ im Reiter „Einstellungen“ (Standard aus). Browser und Apps melden dann Skriptfehler und, nach einem Absturz (z. B. wenn die iOS-App die Seite neu lädt), die letzten Schritte davor: Ansicht, Abspielen, Player, Video-Ereignisse, Lebenszeichen alle 5 s. Im Serverlog als Warnung „Quallenkino-Diagnose [Benutzer · App Version · Gerät]“. Zugangsschlüssel werden entfernt. Ab 12.43.0 auch für die Jellyseerr-Treffer von **Jellyfin Enhanced** in der Suche:
  - dessen Anfragen an `/JellyfinEnhanced/jellyseerr/…` (nur Pfad, Status und Dauer)
  - seine Seerr-Meldungen (zitierte Texte wie der Suchbegriff werden entfernt)
  - ab 12.44.0: wann der Bereich „Entdecken auf Seerr“ eingefügt, verschoben oder entfernt wird (mit Aufrufstelle), Neuaufbau der Suchseite und Adresswechsel mit Stand von Suchfeld und Bereich
  - nach einer Tipp-Pause: ob Enhanced geladen ist, ob Jellyseerr und Suchtreffer eingeschaltet sind und ob der Bereich „Entdecken auf Seerr“ sichtbar ist und wie viele Karten er hat

  Nach der Fehlersuche wieder ausschalten.
- **Lange Beschreibungen** (z. B. YouTube-Kanäle mit vielen Links) zeigt die Detailansicht ab 12.29.2 auf 4 Zeilen gekürzt mit „Mehr“; lange Links brechen um, die Folgenliste bleibt auch auf dem Handy in der Bildschirmbreite.
- Skript und Stylesheet werden mit der Plugin-Version im Link geladen (`?v=…`). So kommen Updates auch in Apps mit Web-Zwischenspeicher (z. B. der iOS-App) sofort an.

**Alle Titel durchstöbern (ab 12.64.0):** Ganz unten auf der Startseite führt ein Link zu allen Filmen und Serien – gleich wie in den TV-Apps Quallenkino (Android TV ab 1.47.0, webOS ab 1.24.0): Banner-Karten, oben der große Infobereich zum Titel unter der Maus, Filter Filme/Serien und Sortierung A–Z, neu hinzugefügt, Erscheinungsjahr oder Bewertung; weitere Titel laden beim Scrollen nach.

### „Wer schaut?“ – Profilauswahl (ab 12.21.0)

Damit jede Person ihre eigenen Vorschläge bekommt, zeigt Jellyfin Web beim Öffnen eine Profilauswahl mit Profilbildern – wie bei Streaming-Diensten. Einschalten im Reiter **„Einstellungen“**, Abschnitt Jellyfin Web: **„Wer schaut?“ – Profilauswahl** (Standard: aus; benötigt ebenfalls **File Transformation**).

- **Ohne PIN:** Jedes Profil meldet sich einmal über **„Profil hinzufügen“** an, danach genügt ein Klick zum Wechseln. Die anderen Profile bleiben dabei angemeldet.
- Die Anmeldungen werden **nur im jeweiligen Browser** gespeichert (wie Jellyfin selbst seine Anmeldung speichert) – nicht auf dem Server und nicht in anderen Geräten.
- Die Auswahl erscheint einmal pro geöffnetem Tab bzw. App-Start, jederzeit erreichbar über **„Profil wechseln“** im Profilmenü. Esc schließt sie.
- **Administratoren werden nie gemerkt** (ab 12.39.0): Sie melden sich jedes Mal mit Passwort an. Beim Wechsel zu einem anderen Profil wird ihr Zugang abgemeldet. Ein Administrator-Profil aus älteren Versionen wird beim nächsten Klick entfernt und abgemeldet.
- **Achtung:** Wer an den Browser kommt, kann jedes gemerkte Profil ohne Passwort öffnen. Nur auf gemeinsam genutzten Geräten einschalten, denen ihr vertraut.
- **„Profile verwalten“** entfernt ein Profil aus diesem Browser und meldet seinen Zugang auf dem Server ab (ab 12.39.0; nicht das gerade angemeldete Profil). Wer sich in Jellyfin über „Abmelden“ abmeldet, macht den gespeicherten Zugang ungültig; das Profil verschwindet dann beim nächsten Klick mit einem Hinweis und kann neu hinzugefügt werden.
- Ohne Profilbild erscheint der Anfangsbuchstabe auf einer Farbe.
- `/LocalRecs/Web/Config` meldet `"ProfilesEnabled": true|false` – so können auch eigene Apps die Einstellung übernehmen.

### Profilbilder aus Figuren (ab 12.22.0)

Jeder Benutzer kann sich ein Profilbild aus einer **Figur** und einer **Hintergrundfarbe** zusammenstellen. In Jellyfin Web geht das im Profilmenü unter **„Profilbild wählen“** oder in „Wer schaut?“ → **„Profile verwalten“** → Profil antippen. Der Server erzeugt daraus ein rundes PNG (512 × 512) und setzt es als Jellyfin-Profilbild. Jeder ändert nur sein eigenes Bild, an den Benutzerrechten ändert sich nichts. Wem in Jellyfin „Benutzereinstellungen ändern“ verboten ist, der darf auch hier nichts ändern. Quallenkino nutzt dieselbe Schnittstelle.

Einstellungen im Reiter **„Einstellungen“**, Abschnitt Jellyfin Web:
- **„Profilbilder aus Figuren wählen“** (Standard: an).
- **Katalog der Profilbilder:** leer bedeutet der Standard aus [Quallenkino-Welten/icons](https://github.com/DrdotHouse2106/Quallenkino-Welten/tree/main/icons) mit rund 100 Figuren: OpenMoji (CC BY-SA 4.0) und eigene Zeichnungen (Superhelden, Märchen & Magie, Weltraum-Abenteuer). Von diesem Katalog kommt auch die Farbpalette.
- **Weitere Kataloge** (eine Adresse pro Zeile): Deren Kategorien werden ergänzt, z. B. aus einem eigenen Icon-Repository.

Format der `icons.json`:

```json
{
  "format": 1,
  "name": "Meine Profilbilder",
  "license": "Lizenz-/Quellenhinweis",
  "colors": ["#e50914", "#2e96e0"],
  "categories": [
    { "id": "tiere", "name": "Tiere", "icons": [
      { "id": "katze", "name": "Katze", "file": "tiere/katze.png" },
      { "id": "hund", "name": "Hund", "url": "https://example.org/hund.png", "fit": "cover" }
    ] }
  ]
}
```

- **IDs:** nur `a–z`, `0–9`, `-` und `_`.
- **`file`** steht relativ zur Katalog-Adresse, **`url`** ist absolut (http/https).
- **Bilder:** PNG, JPEG oder WebP, quadratisch, höchstens 2 MB. Für Figuren am besten PNG mit transparentem Hintergrund (z. B. 256 × 256).
- **`fit`:** `contain` (Standard) setzt die Figur mit 80 % Größe auf die Farbe, `cover` füllt den Kreis.
- **Zwischenspeicher:** Der Server hält den Katalog 6 Stunden und die Bilder 7 Tage vor. Ist die Quelle nicht erreichbar, nutzt er den letzten Stand.

Schnittstelle:

```
GET  /LocalRecs/Avatars                    → { Name, License, Colors, Categories: [{ Id, Name, Icons: [{ Id: "tiere/katze", Name, Fit, ImageUrl }] }], Current? }
GET  /LocalRecs/Avatars/Icons/{kat}/{icon} → Bild (ohne Anmeldung)
POST /LocalRecs/Avatars/Me  { "Icon": "tiere/katze", "Color": "#2e96e0" } → { PrimaryImageTag }   (400: nicht im Katalog, 503: Katalog/Bild nicht erreichbar)
```

`/LocalRecs/Web/Config` meldet `"Avatars": true|false` und `"AvatarCatalogUrl"`.

### Live-TV-Erinnerungen und Kalender (ab 12.20.0)

Sendungen aus dem Programmführer lassen sich merken – einzeln oder als ganze Serie (alle künftigen Ausstrahlungen mit gleichem Titel, gleiche Folgen nur einmal). Gemerktes erscheint in einem **Kalender-Abo (iCal)** pro Benutzer, mit Erinnerung vor Beginn (Standard 10 Minuten). So erinnert das Handy über den eigenen Kalender, ganz ohne zusätzliche App. In Jellyfin Web gibt es dafür mehrere Stellen:
- **Glocke** auf den Kacheln künftiger Sendungen, auf der Startseite und ab 12.24.0 auch im Live-TV-Bereich von Jellyfin (Tab „Programme“). Auf dem PC hat ab 12.25.1 auch die Vorschau-Karte eine Glocke (sie verdeckt sonst die Glocke der Kachel) – für alle Benutzer, auch ohne Aufnahmerecht.
- **Kontextmenü** einer künftigen Sendung (⋮ oder Rechtsklick): „An Sendung erinnern“ und „An Serie erinnern“.
- **Dialog einer Sendung im Fernsehprogramm** sowie Info-Ansicht: „Merken“ und „Serie merken“.
- **Aufnehmen** (ab 12.25.0): In der Info-Ansicht einer Sendung gibt es „Aufnehmen“ und bei Serien „Serie aufnehmen“, auf der Vorschaukarte einen roten Aufnahme-Knopf. Der Status wird angezeigt („Aufnahme geplant ✓“), ein zweiter Klick bricht ab. Es gelten die Aufnahme-Vorgaben von Jellyfin (Vor- und Nachlauf, Pfad). Die Knöpfe sieht nur, wer in Jellyfin Aufnahmen verwalten darf. „Sender einschalten“ ersetzt bei Sendungen „Alle Optionen“, die alte Programmseite wird nicht mehr gebraucht.
- **Profilmenü:** „Erinnerungen im Kalender“ (Abonnieren, Link kopieren, QR-Code, Link erneuern).

In den Programm-Reihen von Jellyfin (Serien, Filme, Sport, Für Kinder, Nachrichten) stehen ab 12.24.0 nur noch künftige Sendungen, nach Beginn sortiert. Laufende Sendungen stehen in „Gerade läuft“.

```
GET    /LocalRecs/Reminders                    → [{ ProgramId, ChannelId, ChannelName, SeriesKey, Name, EpisodeTitle, Overview, StartDate, EndDate, IsSeries }]
                                                 (gemerkte Sendungen + künftige Ausstrahlungen gemerkter Serien, nach Beginn sortiert, bis 2 Tage nach Ende)
POST   /LocalRecs/Reminders/{programId}        → 204 gemerkt (auch wenn schon gemerkt) · 404 unbekannte Sendung · 409 schon vorbei · 403 kein Live-TV
DELETE /LocalRecs/Reminders/{programId}        → 204 entfernt · 404 war nicht gemerkt
GET    /LocalRecs/Reminders/Series             → [{ Key, Name, Added }]
POST   /LocalRecs/Reminders/Series/{programId} → 200 { Key, Name, Added } – Serie dieser Sendung merken · 404 unbekannte Sendung
DELETE /LocalRecs/Reminders/Series/{key}       → 204 · 404 (statt Key geht auch die Id einer Sendung der Serie)
GET    /LocalRecs/Calendar                     → { Url, WebcalUrl, PageUrl, QrUrl } – Abo-Links (Schlüssel wird beim ersten Aufruf erzeugt)
POST   /LocalRecs/Calendar/Renew               → wie oben, mit neuem Schlüssel (alter Link wird ungültig)
GET    /LocalRecs/Calendar/Qr?target=page|webcal|https → QR-Code als SVG (skalierbar, mit Ruhezone; Standard ab 12.23.0: page)
GET    /LocalRecs/Calendar/{token}.ics         → iCal-Feed ohne Anmeldung (der geheime Schlüssel schützt ihn)
GET    /LocalRecs/Calendar/{token}/Abonnieren  → Abo-Seite ohne Anmeldung: Knopf „Im Kalender abonnieren“ (webcal), Link für Google Kalender, „Link kopieren“
```

- **iPhone:** Die Kamera-App öffnet webcal-Links aus einem QR-Code nicht („Im Kalender öffnen“ bewirkt nichts). Deshalb führt der QR-Code ab 12.23.0 auf die Abo-Seite; dort öffnet der Knopf in Safari den Dialog „Kalenderabo hinzufügen“. In der iOS-App öffnet „Im Kalender abonnieren“ ebenfalls diese Seite. Ein leerer Kalender enthält einen unsichtbaren Platzhalter (1.1.2000), weil iOS Abos ganz ohne Ereignis ablehnt.
- Ids (`programId`) mit oder ohne Bindestriche. Alle Endpunkte außer dem `.ics`-Feed brauchen die normale Anmeldung (`Authorization: MediaBrowser Token="…"`, bei Bild-Links `?ApiKey=…`).
- `/LocalRecs/Web/Config` meldet `"Reminders": true`, Apps können die Funktion darüber erkennen.
- Die Abo-Adresse ergibt sich aus der Einstellung „Öffentliche Adresse für Kalender-Links“ oder aus der Anfrage. `X-Forwarded-*`-Header wertet das Plugin ab 12.39.0 nicht mehr selbst aus. Hinter einem Reverse-Proxy also die öffentliche Adresse eintragen oder den Proxy in Jellyfin unter „Netzwerk“ → „Bekannte Proxys“ eintragen.
- iPhone: `webcal://`-Link bzw. QR-Code → Abo bestätigen. Google Kalender: https-Link am PC unter „Weitere Kalender → Per URL“ einfügen.

### Fernsehprogramm-Anbieter „LocalRecs EPG“ (ab 12.26.0)

Der eingebaute XMLTV-Anbieter von Jellyfin entscheidet nur über die Liste „Filmkategorien“, ob eine Sendung ein Film ist. Steht dort z. B. „Komödie“, wird jede Comedy-Serie zum Film. Jellyfin verwirft dann Folge und Folgentitel, und Aufnahmen landen unter `Filme/` statt unter `Serien/…/Season N/`. MagentaTV kennzeichnet Filme nur über das Genre, deshalb lässt sich das mit der Liste allein nicht lösen.

**LocalRecs EPG** ist ein eigener Fernsehprogramm-Anbieter für XMLTV-Quellen (URL oder Pfad, auch `.gz`). Er ersetzt den eingebauten Anbieter, die Senderzuordnung bleibt erhalten. Statt einer Kategorienliste entscheiden **Regel-Bausteine**, jeder einzeln schaltbar (Reiter **„Fernsehprogramm“**):

> Im Jellyfin-Dashboard unter Live-TV zeigt Jellyfin eigene Anbieter eigentlich als „Unknown“ mit einem Link ins Leere. Mit eingeschalteter Quallenkino-Oberfläche für Jellyfin Web (ab 12.38.0) steht dort **„LocalRecs EPG (Quallenkino)“**, und der Eintrag öffnet diesen Reiter.

| Baustein | Wirkung |
|---|---|
| **Serie: Folgennummer** | `episode-num` (xmltv_ns oder onscreen wie `S02E02`, „Staffel 2, Folge 2“, `2x02`) → Serienfolge mit Staffel, Folge und Folgentitel (`sub-title`), egal welche Kategorie |
| **Film** | ohne Folgennummer, mindestens 75 Minuten (einstellbar) **und** ein Film-Merkmal: Regie (`credits/director`), IMDb-Link (`url`) oder eine Film-Kategorie (Standard „Spielfilm“). Das Produktionsjahr (`date`) allein zählt ab 12.27.0 nur, wenn ausdrücklich eingeschaltet, weil Shows und Teleshopping oft eins haben. Nie bei Sport oder Nachrichten. Lange Sendungen ohne Merkmal bleiben „Sonstiges“ |
| **Serie: Folgentitel** | kein Film und kein Sport, aber ein `sub-title` → Serienfolge |
| **Nie Film** (ab 12.29.0) | Kategorien wie Dokumentation, Doku, Reportage, Magazin, Reisen – auch mit Regie und Überlänge |
| **Weder Film noch Serie** (ab 12.29.0) | Teleshopping über Kategorie (Teleshopping, Shopping …) oder Sender (HSE, QVC, 1-2-3.tv, Juwelo …) |
| **Kinder / Nachrichten / Sport** | über Kategorie (als ganzes Wort) **oder** Sender (z. B. KiKA = immer Kinder, Sky Sport = Sport) |

- **Film-Merkmale aus der zweiten Quelle (ab 12.27.0):** Viele EPG-Werkzeuge (z. B. m3u-editor) geben ein abgespecktes XMLTV ohne Regie, Jahr und IMDb weiter, ihre Sender-IDs passen aber zur Tuner-Liste. Deshalb kommen Sendungen und Sender-IDs aus der Programmquelle, Regie, Jahr und IMDb dagegen aus der **„XMLTV-Quelle für Darsteller“** (Reiter „Startseite“). Der Abgleich läuft über Startzeit (±15 Minuten) und Titel, die Sender-IDs dürfen sich unterscheiden. Beim ersten Laden nach dem Start wartet der Anbieter bis zu 2 Minuten auf diese Datei.
- **Genres bleiben vollständig erhalten**, sie schalten nur nicht mehr „Film“ ein.
- Filme bekommen das Jahr aus `date` und die IMDb-ID aus der URL. Serien bekommen eine Serien-Kennung, damit „Serie aufnehmen“ funktioniert.
- Die Kennungen der Sendungen (Id, ShowId, SeriesId) sind dieselben wie beim eingebauten Anbieter. Geplante Aufnahmen und Serienaufnahmen bleiben beim Umstieg erhalten.

**Einrichten (Reiter „Fernsehprogramm“):**
1. Unter „Senderzuordnung, Tuner und Quelle übernehmen von“ den bisherigen XMLTV-Anbieter wählen. Die Quelle nur eintragen, wenn sie sich ändern soll.
2. **„LocalRecs EPG einrichten“**: Der Anbieter wird angelegt, steht an erster Stelle (Jellyfin nutzt ihn vor dem alten) und die Aufgabe „Fernsehprogramm aktualisieren“ startet.
3. Mit **„Regeln testen“** prüfen. Der Test zeigt Anzahl Serien, Filme und Sonstiges, wie viele Sendungen Merkmale aus der Darsteller-Quelle bekommen haben, sowie Beispiele mit Begründung, z. B. „Serie: Folgennummer S02E02“ oder „Film: 105 Min. und Regie (…)“. Mit Titel-Filter und Auswahl wie „nur Filme“.
4. Passt alles, den alten XMLTV-Anbieter unter Dashboard → Live-TV entfernen.

Nach geänderten Regeln: **„Speichern“** und **„Fernsehprogramm neu laden“**. Jellyfin übernimmt dann die neue Einordnung für alle Sendungen.

```
GET  /LocalRecs/Epg/Providers                       → Fernsehprogramm-Anbieter von Jellyfin (Reihenfolge, Senderzuordnungen)
POST /LocalRecs/Epg/Setup   { Path?, FromProviderId? } → LocalRecs EPG anlegen/aktualisieren (Zuordnung übernehmen, an erste Stelle)
POST /LocalRecs/Epg/Refresh                          → Quelle neu laden und Fernsehprogramm aktualisieren
GET  /LocalRecs/Epg/Test?search=&kind=series|movie|other|kids|news|sports&limit=50&path=
                                                     → Zählung und Beispiele mit Begründung (nur Admins)
```

**EPG-Quelle:** Die Datei kommt z. B. von m3u-editor oder einem eigenen Skript. [`extras/epg-enrich`](extras/epg-enrich/) enthält die Fassung für epgshare01 mit Bundesliga-Paarungen. Es mischt auf Wunsch 14 Tage MagentaTV ein (über iptv-org/epg, Dateien unter [`extras/epg-enrich/magentatv`](extras/epg-enrich/magentatv/)) und ergänzt Bundesliga-Paarungen.

### Schnittstelle für TV-Apps

**Problemberichte (ab 12.63.0):** Bricht jemand einen Titel mehrmals gleich wieder ab, kann die App fragen „Ups, gab es hier ein technisches Problem?“ und einen Bericht schicken: `POST /LocalRecs/ProblemReports` (angemeldeter Benutzer) mit `{ "ItemId", "Device", "Summary", "Playback", "Tracks", "Output", "Error", "Log": ["…"] }` → `{ "Id" }`. Der Titel kommt vom Server (nur sichtbare Titel), Zugangsschlüssel in Feldern und Log werden entfernt, höchstens 100 Log-Zeilen, 10 Berichte je Benutzer und Stunde (sonst 429). Gespeichert nur auf dem Server in `plugins/LocalRecs/problemberichte.json`. Administratoren sehen die Berichte im Reiter **„Problemberichte“** (offen/erledigt, Notiz, löschen) oder über `GET /LocalRecs/ProblemReports?status=offen|erledigt`, `POST /LocalRecs/ProblemReports/{id}` mit `{ "Status", "Note" }` und `DELETE /LocalRecs/ProblemReports/{id}`. Erledigte Berichte werden nach 90 Tagen gelöscht, höchstens 500 bleiben gespeichert.

**Banner des Tages („Billboard“, ab 12.41.0):** `GET /LocalRecs/Billboard?limit=5&utcOffsetMinutes=120` (gleichbedeutend: `/LocalRecs/Banner?count=5`) liefert für den angemeldeten Benutzer Filme und Serien für den großen Banner, in Anzeige-Reihenfolge, nur Titel mit Hintergrundbild. Antwort wie `/LocalRecs/Recommendations` (`{ "Items": [...], "TotalRecordCount": n }`), dazu `"Reasons": { "<Id>": "Weiterschauen" | "Neue Folgen" | "Fortsetzen" }` für Titel, die gerade passen. `/LocalRecs/Web/Config` meldet `"Billboard": true`.
- **Zwei Töpfe (ab 12.42.0):** etwa 60 % **Entdecken** aus den besten 30 Empfehlungen (Filme und Serien abwechselnd) und etwa 40 % **gerade passend**:
  - angefangene Serien mit noch ungesehenen Folgen (zuletzt gesehen in den letzten 60 Tagen); „Neue Folgen“, wenn seitdem welche dazugekommen sind
  - angefangene Filme
  - Die beiden Töpfe wechseln sich ab, Entdecken zuerst. Fehlt einer, füllt der andere auf.
- **Gewichtet zufällig:** Weiter oben Empfohlenes und zuletzt Gesehenes kommt öfter dran. Der Startwert ist Datum plus Benutzer. Deshalb ist die Auswahl **am selben Tag auf allen Geräten gleich** und am nächsten Tag neu. Der Tag wechselt um Mitternacht in der Zeitzone der App (`utcOffsetMinutes`, sonst die des Servers). Fallen Titel im Laufe des Tages weg (gesehen, „Später“), rücken andere nach.
- **Abends unter der Woche** (Sonntag bis Donnerstag, 17–22 Uhr) zählen Filme über 100 Minuten nur halb.
- **Seltener kommen:**
  - Titel aus dem Banner der letzten Tage: gestern ×0,15, vorgestern ×0,3, innerhalb einer Woche ×0,6
  - Titel, die an mehreren Tagen gezeigt, aber nie geöffnet wurden: ab 2 Tagen ×0,5, ab 4 Tagen ×0,25
  - Empfehlungen, die lange unbeachtet in den Reihen stehen: ab 14 Tagen ×0,5, ab 30 Tagen ×0,3
- **„Später“:**
  - `POST /LocalRecs/Billboard/Later` mit `{ "ItemId": "…", "Days": 21 }` (Tage optional, 1–90) nimmt einen Titel aus dem Banner.
  - `GET /LocalRecs/Billboard/Later` listet die Titel mit `Until`.
  - `DELETE /LocalRecs/Billboard/Later/{itemId}` holt einen Titel zurück.
  - Die Empfehlungen bleiben davon unberührt.
- Gemerkt werden in `plugins/LocalRecs/banner.json` die Auswahl der letzten 14 Tage und in `banner-spaeter.json` die „Später“-Titel, jeweils nur Titel-IDs.

**Identitätsnachweis im Heimnetz (ab 12.35.0):** Bevor eine App ihren Zugangsschlüssel unverschlüsselt (http) an eine lokale Adresse schickt, kann sie prüfen, dass dort wirklich ihr Server antwortet:

```
GET /LocalRecs/Identity/Challenge?nonce=<32 Zufallsbytes als 64 Hex-Zeichen, klein>
Header: X-Device-Id: <Jellyfin-Geräte-ID der App>
→ { "ServerId": "<ohne Bindestriche, klein>", "Host": "<Adresse, wie der Server sie sieht>", "Proofs": ["<hex>", …] }
```

`Proof = hex(HMAC-SHA256(Schlüssel = SHA-256(UTF-8 Zugangsschlüssel), Nachricht = UTF-8 "nonce|ServerId|host"))`, `host` = die angesprochene Adresse in Kleinbuchstaben mit Port, z. B. `192.168.1.10:8096`. Die App rechnet den Proof selbst aus und schickt ihren Schlüssel nur, wenn er in `Proofs` steht (ein Eintrag je Anmeldung des Geräts) und `ServerId` stimmt. Ohne Anmeldung, aber nur bei **direkter Verbindung aus dem lokalen Netz** (laut Jellyfins Netzwerkeinstellung, keine Weiterleitungs-Header wie `X-Forwarded-For`) – sonst 403. So kann ein falscher Server die Anfrage nicht über das Internet an den echten durchreichen; die angesprochene Adresse ist Teil des Proofs. Höchstens 30 Anfragen pro Minute und Adresse (429). `Proofs` enthält ab 12.39.0 immer mindestens 4 Einträge in zufälliger Reihenfolge (aufgefüllt mit Zufallswerten), damit die Antwort nicht verrät, ob ein Gerät bekannt ist.

**Mit Server-API-Schlüssel (ab 12.54.1):** Alle `/LocalRecs`-Endpunkte gelten für den angemeldeten Benutzer des Tokens. Mit einem Server-API-Schlüssel (Dashboard → API-Schlüssel), der keinen Benutzer hat, oder als Administrator gibt `?userId=<Benutzer-ID>` den Benutzer an; ohne Benutzer antwortet der Server mit 400 und einem Hinweis. Normale Benutzer sehen über `userId` nie fremde Daten. Ab 12.55.1 gilt `userId` für Administratoren nur bei lesenden Anfragen (GET); Änderungen (z. B. `Behavior/Search`, `Behavior/View`, Erinnerungen) schreiben immer in das eigene Profil. Mit Server-API-Schlüssel bleibt `userId` auch zum Schreiben nötig.

**Private Daten nur für den Benutzer selbst (ab 12.59.0):** Suchbegriffe und angesehene Titel (`/LocalRecs/Behavior/Search`, `/View`, `/Me`), Erinnerungen und der Kalender-Link (`/LocalRecs/Reminders…`, `/LocalRecs/Calendar…`), „Später ansehen“ (`POST /LocalRecs/Billboard/Later`) und „Weniger davon“ (`/LocalRecs/LiveTv/Feedback`) gelten immer für den angemeldeten Benutzer des Tokens. `userId` wird dort ignoriert – auch für Administratoren; ein Server-API-Schlüssel (ohne Benutzer) bekommt dort nichts (400 bzw. 401). Der Kalender-Link wird weiter beim ersten `GET /LocalRecs/Calendar` angelegt (die Apps nutzen das so); Jellyfin meldet über ein Token im Kopf an, nicht über Cookies, darum kann eine fremde Seite diesen Aufruf nicht auslösen.

Eigene Apps (z. B. [Jellyfin-TV-Client](https://github.com/DrdotHouse2106/Jellyfin-TV-Client) für Android TV / Fire TV), holen die Empfehlungen direkt:

```
GET /LocalRecs/Recommendations?type=movies|series|livetv&limit=20
```

- Nur für den **angemeldeten Benutzer** (normales Jellyfin-Token, kein Admin nötig).
- Antwort wie bei Jellyfin üblich: `{ "Items": [ … ], "TotalRecordCount": n }` – dieselben Einträge wie in den Startseiten-Zeilen.
- `limit` ist optional; ohne `limit` gilt die Anzahl aus den Plugin-Einstellungen.

**„Dein Kinojahr“ (ab 12.66.0):**

```
GET /LocalRecs/YearInReview?year=2026&utcOffsetMinutes=60
```

- Jahresrückblick für den **Benutzer des Tokens** (kein Admin, `userId` wird ignoriert): `hours`, `movies`, `episodes`, `series`, `topGenres`, `topItems`, `topPeople`, `busiestMonth`, `longestStreakDays`, `firstItem`. Feldnamen klein geschrieben, Felder ohne Wert fehlen, `available: false` bei weniger als 5 gesehenen Filmen und Folgen. Ohne `year`: das laufende Jahr, im Januar das Vorjahr.
- **Woher die Zahlen kommen:** Jellyfin merkt sich je Titel nur das Datum der letzten Wiedergabe. Bis zum Update zählt deshalb jeder Titel einmal mit seiner vollen Laufzeit, in dem Jahr, in dem er zuletzt gesehen wurde (`basis: "lastPlayed"`). Ab 12.66.0 schreibt das Plugin jede Wiedergabe mit (`plugins/LocalRecs/abspiel-journal.json`: Titel, Beginn, gelaufene Sekunden, zu Ende gesehen); ab dann sind die Zahlen genau (`basis: "mixed"` bzw. `"journal"`, `journalSince`). Das Journal läuft nur, wenn „Verhalten“ eingeschaltet ist und der Benutzer das Merken nicht abgeschaltet hat; Ausschalten oder „Alles löschen“ unter „Was Quallenkino sich merkt“ löscht es.
- Nur Titel, die das Profil sehen darf. Live-TV zählt nicht mit.
- In Jellyfin Web: vom 1. Dezember bis 31. Januar ein Hinweis auf der Startseite nach „Weiterschauen“ und „Als Nächstes“, sonst im Profilmenü unter „Quallenkino“ → „Dein Kinojahr“.
- Alle Felder, die Genauigkeit und der für alle Apps verbindliche Aufbau der Seite: [docs/kinojahr.md](docs/kinojahr.md).

Außerdem (ab 12.6.0):

```
GET /LocalRecs/Top10?type=all|movies|series&days=60&limit=10
```

- **„Top 10 bei euch“**: die meistgesehenen Filme und Serien **aller Benutzer** der letzten `days` Tage. Zuerst zählt, wie viele verschiedene Personen einen Titel geschaut haben, dann die Anzahl der Wiedergaben; Folgen zählen für ihre Serie.
- Kein Admin nötig. Geliefert werden nur Titel, die der angemeldete Benutzer sehen darf – keine Namen, keine Einzeldaten.

Besetzung von Live-TV-Sendungen (ab 12.7.1, nur mit gesetzter „XMLTV-Quelle für Darsteller“):

```
GET /LocalRecs/LiveTv/Program/{programId}/Credits
GET /LocalRecs/LiveTv/Credits?ids=id1,id2,…   (bis 200 IDs)
```

- `programId` ist die Jellyfin-ID der Sendung (LiveTvProgram). Normales Token, der Benutzer braucht Live-TV-Zugriff.
- Antwort: `{ "ProgramId", "Matched", "Actors": [{ "Name", "Role" }], "Directors", "Writers", "Year", "Country", "Episode", "ImdbId", "TmdbId" }`. Ohne Treffer in der XMLTV-Datei `Matched: false` (HTTP 200). Unbekannte ID: 404 bzw. bei mehreren IDs nicht in der Antwort enthalten.

**Welten wie bei Disney+ (ab 12.10.0):** Marvel, Star Wars, DC, Pixar, Disney, DreamWorks, Illumination, Harry Potter, Mittelerde, James Bond, Jurassic Park, Studio Ghibli. Welche Titel dazugehören, steht in einer **gepflegten Liste auf GitHub** – ab 12.12.0 im eigenen Repository [Quallenkino-Welten](https://github.com/DrdotHouse2106/Quallenkino-Welten), dort wöchentlich vollständig aus TMDB aktualisiert (auch angekündigte Titel); von Hand ergänzte Titel und Ausschlüsse stehen in dessen `regeln.json` und gehen nie verloren: Studios, Namen von Jellyfin-Sammlungen und einzelne Titel per TMDB-/IMDb-/TVDB-ID, dazu Ausschlüsse. Das Plugin lädt die Liste täglich und behält bei Fehlern den letzten Stand; die Bibliothek wird nicht verändert. Wer eine andere Zuordnung möchte, trägt im Reiter **„Einstellungen“** unter **„Welten-Liste“** einen Link zu einer eigenen Datei ein (leer = nur die Regeln aus dem Textfeld). Im Reiter **Welten** steht pro Welt, welche Titel warum dazugehören, dazu Vorschläge für fehlende Titel mit fertiger Zeile zum Einfügen in die Liste. Angezeigt werden nur Welten mit mindestens 5 Titeln.

```
GET /LocalRecs/Worlds                              → Welten des Benutzers (zuletzt geschaute zuerst)
GET /LocalRecs/Worlds/{id}/Recommendations?limit=20 → Titel der Welt, persönlich sortiert
GET /LocalRecs/Worlds/Recent?limit=20              → zuletzt geschaute Welt mit Titeln („Mehr aus dem …-Universum“), sonst 204
GET /LocalRecs/Worlds/{id}/Items?sort=year|year-asc|name|rating|added|chrono&type=movies|series&startIndex=0&limit=100
                                                   → alle Titel der Welt (auch gesehene), z. B. für die Welt-Seite (ab 12.15.0)
```

- Sortiert nach dem Geschmack des Benutzers (ohne Verlauf nach Bewertung). Der nächste ungesehene Teil einer begonnenen Filmreihe steht vorne. Gesehene, angefangene und mit „Gefällt mir nicht“ bewertete Titel fehlen, Serien bleiben bis zur letzten Folge.
- Die Begründungen der Welt-Titel stehen ebenfalls in `/LocalRecs/Recommendations/Reasons`.
- **Chronologie (ab 12.55.0):** Bringt eine Welt in der Welten-Liste eine Reihenfolge nach Handlungszeit mit (Feld `chronologie` in `regeln.json`, zuerst für Star Trek), steht in `/LocalRecs/Worlds` das Feld `Chronology`: eine Liste aus Abschnitten `{ "Section": "Kelvin-Zeitlinie (alternativ)" }` und Titeln `{ "ItemId": "<Jellyfin-Id>", "Label": "2151", "Seasons": [1, 2] }`. `Seasons` fehlt, wenn die ganze Serie gemeint ist; dieselbe Serie kann mit verschiedenen Staffeln mehrfach vorkommen. Enthalten sind nur Titel, die der Benutzer sehen darf; ein Abschnitt erscheint nur, wenn danach ein Titel folgt. Ohne Liste fehlt das Feld (`null`). `…/{id}/Items?sort=chrono` sortiert die Titel nach ihrer ersten Stelle in der Chronologie, der Rest folgt nach Jahr. Im Web-Modul gibt es auf der Welt-Seite dann die Sortierung **„Chronologisch (Handlungszeit)“** mit Abschnittsüberschriften und der Zeitangabe unter jeder Karte; Standard bleibt „Neueste zuerst“.
- **Fehlende Titel (ab 12.60.0):** Filme und Serien der Welten-Liste, die in keiner Bibliothek liegen, zeigt die Welt-Seite als **„Fehlt“** (abgedunkelt) – in der normalen Ansicht unter „Noch nicht in der Bibliothek“, in der Chronologie an ihrer Stelle; im Kopf steht „x Titel · y fehlen“. Ein Klick öffnet die Entdecken-Ansicht mit Stand bei Jellyseerr, **„Anfragen“** und Trailer (deutsch, KinoCheck, Vollbild); noch nicht erschienene Titel mit Kinohinweis. Das Web-Modul zeigt sie nur, wenn Jellyseerr über Jellyfin Enhanced für den Benutzer eingerichtet ist. Nur Titel mit TMDB-ID und Typ; Titel über der Altersfreigabe fehlen. Ab 12.60.1 nie Platzhalter („Untitled …“), Titel ohne Datum oder Kurzfilme (Filme unter 40 Minuten). Daten von TMDB je Titel 24 Stunden zwischengespeichert. Schalter **„Welten: fehlende Titel zeigen“** im Reiter „Einstellungen“ (Standard an). API: `GET /LocalRecs/Worlds/{id}/Missing` → `{ "Enabled", "Items": [ { dieselben Felder wie bei `/LocalRecs/Discover` (`TmdbId`, `MediaType`, `Title`, `Year`, `Overview`, `PosterUrl`, `BackdropUrl`, `ReleaseDate`, `Released`, `ReleaseText`, `Genres`, `OfficialRating`, `RuntimeMinutes`, `Providers`, `TrailerKey`, `TrailerName`, `TrailerLanguage`, `TrailerSource` …), `ChronologyIndex` } ], "Chronology": [ { "Index", "Section" } | { "Index", "ItemId", "Label", "Seasons" } | { "Index", "Missing": true, "TmdbId", "MediaType", "Label", "Seasons" } ] | null, "TotalRecordCount" }`. `Enabled` ist `false`, wenn der Schalter aus ist; ob Jellyseerr nutzbar ist, prüfen die Apps selbst (wie im Entdecken-Dialog).
- **Abschnitte (ab 12.61.0):** Welten mit `abschnitte` in der Welten-Liste (Disney, Marvel, DC, Horror-Klassiker, Star Wars, Star Trek, Alien & Predator) zeigen die normale Ansicht wie die Marken-Kacheln bei Disney+ in Abschnitten, z. B. Disney: „Animations-Klassiker und neue Disney-Animation“, „Realverfilmungen“, „Abenteuer und Fantasy“, „Familienfilme und Sonstiges“, „Serien“; Horror je Filmreihe. Jeder Titel gehört zu genau einem Abschnitt (aus der Liste; Titel, die nur über Studio oder Sammlung dazugehören, in den letzten). Im Web-Modul ist „Nach Abschnitten“ dann die erste Sortierung; die Chronologie bleibt unverändert. `/LocalRecs/Worlds` meldet `HasSections`. API: `GET /LocalRecs/Worlds/{id}/Sections` → `{ "MissingEnabled", "Sections": [ { "Key", "Title", "ItemIds": [Jellyfin-IDs, neueste zuerst], "Missing": [fehlende Titel wie bei `/Missing`, persönlich sortiert, `Minor` zuletzt] } ] }` in Anzeigereihenfolge (Abschnitte ohne Titel fallen weg).
- **Fehlende Titel persönlich sortiert (ab 12.61.0):** Statt nach Jahr nach dem, was zum Benutzer passt: Genres des Gesehenen (Favoriten und „Gefällt mir“ zählen mehr), gesehene Teile derselben Filmreihe, Suchbegriffe der letzten 60 Tage, dazu TMDB-Bewertung und -Beliebtheit; neuere und angekündigte passende Titel leicht vorn. Felder `MatchScore` (0–100) und `Reason` („Weil du „Halloween“ gesehen hast“, „Du hast nach „…“ gesucht“, „Passt zu deinen Genres: Horror, Thriller“), dazu `Section` und `Minor`: in Abschnitten mit `min_stimmen_fehlend` (Disney ohne Animation, Horror, Serien) sind wenig bekannte Titel (weniger Stimmen bzw. bei Unveröffentlichten geringe Beliebtheit) `Minor` und stehen im Web-Modul hinter **„Alle anzeigen“**; der Animations-Kanon bleibt vollständig. Das Profil wird je Benutzer 10 Minuten zwischengespeichert, die TMDB-Daten weiter global. Ab 12.61.1: Suchbegriffe zählen nur als ganze Wörter oder Titelanfang (mindestens 4 Buchstaben; von Tippzwischenständen nur der längste, Treffer im deutschen Titel mehr als im Originaltitel); der Genre-Grund nennt nur die ersten beiden (Haupt-)Genres; noch nicht erschienene Titel ohne Reihen- oder Suchbezug stehen hinter Erschienenem mit Bezug, Termine mehr als ein Jahr in der Zukunft werden deutlich abgewertet.
- **Logos (ab 12.13.0):** Hat eine Welt in der Liste ein Logo (Link, z. B. auf ein TMDB-Firmenlogo), steht in `/LocalRecs/Worlds` das Feld `LogoUrl` (`/LocalRecs/Worlds/{id}/Logo`). Das Plugin lädt das Bild, speichert es auf dem Server zwischen und liefert es ohne Anmeldung aus – Apps sprechen also nur den Jellyfin-Server an. Erlaubt sind nur https-Adressen bzw. Bilder neben einer lokalen Liste. **Ab 12.59.0** nur noch von `image.tmdb.org`, `assets.fanart.tv`, `raw.githubusercontent.com` und dem Host der eingestellten Welten-Liste, nie von Adressen im lokalen oder privaten Netz (geprüft nach der DNS-Auflösung), ohne Weiterleitungen und nur als PNG, JPEG, WebP oder GIF (am Inhalt erkannt; SVG wird abgelehnt). Ausgeliefert mit `X-Content-Type-Options: nosniff` und `Content-Security-Policy: default-src 'none'; sandbox`. Ab 12.14.0 kann eine Welt mehrere Logos in Reihenfolge haben, darunter Reihen-Logos von **fanart.tv** (`fanart:collection/{TMDB-Sammlung}`, z. B. Star Wars, Wizarding World, Mittelerde, Jurassic Park, James Bond) – dafür im Reiter **„Einstellungen“** den eigenen fanart.tv-API-Schlüssel eintragen; ohne Schlüssel gelten die Studio-Logos von TMDB. Frühere IDs einer Welt (`aliase`, z. B. `harry-potter` nach der Umbenennung in „Wizarding World“) funktionieren in allen Adressen weiter.
- **Welten-Trailer (ab 12.16.0):** `/LocalRecs/Worlds` nennt je Welt `TrailerItemId`, `TrailerItemName` und `TrailerId` – einen Titel der Welt mit **lokalem Trailer** (Datei im Ordner `Trailers/` bzw. mit Endung `-trailer`, z. B. von Trailarr) und dessen ersten Trailer. Apps können ihn wie bei Disney+ beim Fokus auf eine Welt-Kachel oder im Kopf der Welt-Seite im Hintergrund abspielen (`/Videos/{TrailerId}/stream` bzw. PlaybackInfo). Gewählt wird einer der sieben zuletzt hinzugefügten Titel mit Trailer – ab 12.16.1 täglich wechselnd, innerhalb eines Tages gleich; in der Liste lässt sich je Welt ein Titel festlegen (`"trailer": 671` als TMDB-ID oder `{ "imdb": "…", "typ": "film" }`). Ohne lokalen Trailer bleiben die Felder leer.
- `TmdbCollectionIds` (ab 12.10.1) nennt die TMDB-Sammlungen einer Welt (per Name zugeordnet oder mit mindestens einem Titel der Welt). Darüber kann eine App fehlende Teile z. B. bei Jellyseerr nachschlagen und zum Anfragen anbieten.

**Daumen hoch/runter (ab 12.6.0):** „Gefällt mir“ zählt bei gesehenen Titeln wie ein Favorit. Bei nie gespielten Titeln zählt es ab 12.17.0 nur schwach (30 % eines gesehenen Titels, ohne Favoriten-Bonus) – Jellyfin Enhanced nutzt „Gefällt mir“ z. B. als Merkliste für angefragte Titel, das ist kein echtes Urteil. „Gefällt mir nicht“ wird nie empfohlen und macht ähnliche Titel seltener. Bewerten lässt sich in der TV-App auf der Detailseite (gespeichert wird in Jellyfin selbst).

**Gut zu wissen**
- Jeder Benutzer sieht nur seine eigenen Empfehlungen.
- Schon gesehene oder angefangene Filme verschwinden sofort aus der Zeile, nicht erst bei der nächsten Berechnung.
- Beim Umstieg von einer älteren Version entfernt das Plugin die alten Bibliotheken „Empfohlene Filme/Serien – Name“ und den Ordner mit den Verknüpfungen. Die Medien selbst werden nicht angefasst. Doppelte Einträge bei „Weiterschauen“ verschwinden nach dem nächsten Bibliotheks-Scan.
- Benutzer, die durch Version 12.1 von „Zugriff auf alle Bibliotheken“ auf eine Liste umgestellt wurden, behalten diese Liste. Falls gewünscht, den Haken unter Dashboard → Benutzer → Bibliothekszugriff wieder setzen.

## Häufige Probleme

Jeweils **Symptom**, **Ursache** und **Lösung**. Wird laufend ergänzt.

### Zeitabhängige Zeilen

**„Vor dem Kinostart“ erscheint nie.**
- Ursache: Ohne TMDB-Schlüssel gibt es keine Starttermine. Die Teile werden nur einmal pro Woche nachts abgefragt, und die Zeile erscheint nur, wenn in den nächsten 4 Wochen ein Teil einer Reihe aus der Bibliothek startet.
- Lösung: Den TMDB-Schlüssel eintragen und die Aufgabe „Empfehlungen aktualisieren“ einmal von Hand starten.

**„Läuft heute im TV“ bleibt leer.**
- Ursache: Das Profil hat keinen Live-TV-Zugriff, das Fernsehprogramm reicht nicht bis heute Abend, oder Sendungen und Bibliothek haben weder gemeinsame IDs noch denselben Titel (bei Filmen zusätzlich das Jahr ±1).
- Lösung: Den Live-TV-Zugriff im Benutzerprofil prüfen und das Fernsehprogramm aktualisieren. Weichen nur die Titel ab, hilft eine EPG-Quelle mit IMDb- oder TMDB-IDs.

### Installation und Update

**Das Plugin taucht im Katalog nicht auf.**
- Ursache: Das Repository ist nicht eingetragen, oder die Adresse ist falsch.
- Lösung: Dashboard → Plugins → Repositories → `https://raw.githubusercontent.com/DrdotHouse2106/Quallenkino-Plugins/main/manifest.json` eintragen und den Katalog neu laden. Ist zusätzlich das alte Einzel-Repository eingetragen, erscheint das Plugin doppelt. Dann das alte entfernen.

**Nach Installation oder Update ändert sich nichts.**
- Ursache: Jellyfin lädt Plugins nur beim Start.
- Lösung: Den Jellyfin-Server neu starten. Vorher unter Dashboard → Aktivität bzw. `GET /Sessions` prüfen, dass niemand gerade schaut. Danach den Browser mit Strg+F5 neu laden, in der iOS-App nach unten ziehen, in der Android-App die App neu starten.

**Nach einem Update melden alle `/LocalRecs`-Adressen Fehler 500.**
- Ursache: Zwei Versionen des Plugins sind gleichzeitig geladen, meist nach einer Umbenennung.
- Lösung: Unter Dashboard → Plugins die alte Version deinstallieren und Jellyfin noch einmal neu starten. Ab 12.29.0 räumt das Plugin alte Ordner beim Start selbst weg.

**Die Einstellungen sind nach einem Update weg.**
- Ursache: Ältere Versionen konnten bei doppelt geladenem Plugin die Einstellungsdatei überschreiben.
- Lösung: Vor jedem Speichern liegt eine Sicherung unter `plugins/configurations/Jellyfin.Plugin.LocalRecs.sicherungen/`. Wiederherstellen per `POST /LocalRecs/Config/Backups/{name}/Restore`. Schlüssel (TMDB, Trakt, fanart.tv) sind darin nicht enthalten und bleiben beim Wiederherstellen erhalten.

### Startseite und Banner

**Die Empfehlungszeilen erscheinen nicht.**
- Ursache:
  - File Transformation fehlt, oder die Quallenkino-Startseite ist für dieses Profil ausgeschaltet („Jellyfin-Startseite anzeigen“).
  - Oder es wurde noch nichts berechnet.
- Lösung:
  - Im Plugin den Reiter **„Startseite“** öffnen; er zeigt, was fehlt.
  - Unten auf der Jellyfin-Startseite „Startseite im Quallenkino-Stil anzeigen“ antippen.
  - Dashboard → Geplante Aufgaben → „Empfehlungen aktualisieren“ starten.
  - Native Apps (Android TV, Fire TV, Roku, Swiftfin) zeigen die Zeilen grundsätzlich nicht.

**Die Quallenkino-Oberfläche erscheint nicht.**
- Ursache: File Transformation fehlt, der Schalter für die Oberfläche ist aus, oder der Browser bzw. die App zeigt noch die alte Seite.
- Lösung: File Transformation installieren, im Reiter „Einstellungen“ die Jellyfin-Web-Schalter prüfen, dann neu laden (Strg+F5, in der iOS-App nach unten ziehen).

**Nach Abmelden und Anmelden als anderer Benutzer lädt die Startseite endlos (bis 12.52.0).**
- Ursache: Der Ladevorgang des vorigen Benutzers galt noch als laufend, die neue Startseite lud deshalb nicht.
- Lösung: Ab 12.52.1 behoben. Bis dahin hilft Neuladen (Strg+F5 bzw. in der iOS-App nach unten ziehen).

**Im Quallenkino-Player fehlt im Browser der Vollbildknopf (bis 12.66.1).**
- Ursache: Der Knopf richtete sich nach Jellyfins eigenem, verstecktem Knopf und konnte dabei eine alte Player-Seite erwischen.
- Lösung: Ab 12.66.2 behoben. Bis dahin die Taste **F** drücken oder unter ⋮ den „Klassischen Player“ wählen.

**Der große Banner zeigt immer dasselbe.**
- Ursache:
  - Vor 12.41.0 kam der Banner aus den obersten Empfehlungen, und die bleiben bei gleichem Sehverhalten gleich.
  - Ab 12.41.0 wechselt er täglich. Innerhalb eines Tages und eines geöffneten Tabs bleibt er aber absichtlich gleich.
  - Bei sehr wenigen Empfehlungen gibt es kaum etwas zum Wechseln.
- Lösung:
  - Auf mindestens 12.41.0 aktualisieren.
  - Titel, die gerade nicht passen, mit **„Später“** für drei Wochen aus dem Banner nehmen.
  - Titel ohne Hintergrundbild kommen nicht in den Banner. Lücken findet der **Metadaten-Check**.

**Die Empfehlungen wirken veraltet, die Aufgabe „Empfehlungen aktualisieren“ steht auf „Abgebrochen“.**
- Ursache: Ein Neustart (z. B. beim Plugin-Update) hat den nächtlichen Lauf unterbrochen.
- Lösung: Die Aufgabe unter Dashboard → Geplante Aufgaben von Hand starten. Sind die Daten älter als 24 Stunden, startet sie nach dem nächsten Serverstart von selbst.

**Die Empfehlungen passen schlecht.**
- Ursache: Den Titeln fehlen Metadaten (Genres, Stichwörter, TMDB/IMDb-ID), oder es ist noch wenig gesehen.
- Lösung: Im Reiter **„Metadaten“** den Check laufen lassen, lückenhafte Titel neu abrufen und nicht erkannte Titel in Jellyfin über „Identifizieren“ zuordnen.

### Suche und Jellyseerr

**In der Suche erscheinen keine Jellyseerr-Treffer.**
- Ursache:
  - Die Jellyseerr-Treffer kommen nicht von Quallenkino, sondern vom Plugin **Jellyfin Enhanced**. Dort müssen Jellyseerr und „Suchergebnisse anzeigen“ eingeschaltet sein, die Jellyseerr-Adresse muss vom Server aus erreichbar sein, und der Benutzer muss in Jellyseerr mit Jellyfin verknüpft sein.
  - Speziell in der iOS-App „Jellyfin Mobile“ ist ein Fall bekannt, in dem Enhanced die Treffer abruft und aufbaut, der Bereich danach aber wieder verschwindet. Im Desktop-Browser funktioniert es. Die Ursache wird noch untersucht; dieser Eintrag wird ergänzt.
- Lösung:
  - Die Einstellungen von Jellyfin Enhanced prüfen. `GET /JellyfinEnhanced/jellyseerr/status` muss `{"active":true}` liefern.
  - Bei Problemen in nur einer App die **Diagnose** einschalten (siehe unten). Sie protokolliert die Jellyseerr-Anfragen von Enhanced und ob der Bereich erscheint.

### Live-TV und Fernsehprogramm

**Serien landen als Filme in der Aufnahme bzw. bei den Filmen.**
- Ursache: Der eingebaute XMLTV-Anbieter von Jellyfin entscheidet nur über eine Kategorienliste.
- Lösung: Den Anbieter **„LocalRecs EPG“** verwenden (Dashboard → Live-TV → Fernsehprogramm-Anbieter → hinzufügen) und die Regeln im Reiter **„Fernsehprogramm“** anpassen. Danach „TV-Programmdaten aktualisieren“.

**Eine Sendung wird falsch als Film erkannt (z. B. eine lange Doku oder Reisesendung).**
- Ursache: Regie und Überlänge sehen nach Film aus.
- Lösung: Die Kategorie der Sendung unter **„Nie Film“** eintragen (Standard: Dokumentation, Doku, Dokumentarfilm, Dokumentarreihe, Reportage, Magazin, Reisen) und das Programm aktualisieren. Mit „Regeln testen“ im Reiter „Fernsehprogramm“ lässt sich die Einordnung der Sendungen prüfen.

**Der Anbieter steht im Dashboard als „Unknown“, ein Klick führt zu „Seite nicht gefunden“.**
- Ursache: jellyfin-web kennt nur seine eingebauten Anbieter.
- Lösung: Ab 12.38.0 heißt der Eintrag mit eingeschalteter Quallenkino-Oberfläche „LocalRecs EPG (Quallenkino)“ und öffnet die Einstellungen. Sonst: Dashboard → Plugins → Quallenkino → „Fernsehprogramm“.

**Darsteller, Regie oder Jahr fehlen bei Sendungen.**
- Ursache: Die Programmquelle liefert diese Angaben nicht.
- Lösung:
  - Im Reiter „Startseite“ eine **„XMLTV-Quelle für Darsteller“** eintragen: Pfad im Jellyfin-Container oder URL, `.xml` oder `.xml.gz`, höchstens 250 MB entpackt.
  - Bei Docker den Ordner einbinden, am besten nur lesend.
  - Die Quelle ist optional. Beim Start wartet das Plugin nicht auf sie.

**Der Kalender-Link zeigt auf eine interne Adresse.**
- Ursache: Hinter einem Reverse-Proxy sieht Jellyfin nur die interne Adresse.
- Lösung: Im Reiter „Einstellungen“ die **„Öffentliche Adresse für Kalender-Links“** eintragen oder den Proxy in Jellyfin unter Netzwerk → „Bekannte Proxys“ eintragen.

### Trakt und TMDB

**Persönliche Trakt-Empfehlungen erscheinen nicht.**
- Ursache: Sie sind pro Benutzer **standardmäßig aus** und laufen nur, nachdem der Benutzer sie selbst eingeschaltet hat.
- Lösung:
  - Im Profilmenü „Trakt-Empfehlungen“ einschalten.
  - Für eine eigene Verbindung muss der Admin unter „Ähnliche Titel von TMDB und Trakt“ eine Trakt-App eintragen (Client-ID und Client-Secret). Der Benutzer meldet sich dann per Gerätecode auf trakt.tv an.
  - Alternativ wird die Verknüpfung des Trakt-Plugins nur lesend mitgenutzt.

**Wo liegt der Trakt-Zugang, wie werde ich ihn los?**
- Antwort: Er liegt nur auf dem Server in `plugins/LocalRecs/trakt-konten.json`, nur für Jellyfin lesbar. Er geht nie an den Browser und steht in keinem Log und keiner Sicherung. „Verbindung trennen“ löscht ihn und widerruft ihn bei Trakt.

**„Ähnlich wie …“ von TMDB/Trakt bleibt leer.**
- Ursache: Es gibt keinen TMDB-Schlüssel, der Server erreicht TMDB nicht, oder den Titeln fehlt die TMDB/IMDb-ID.
- Lösung:
  - Der Reiter „Einstellungen“ zeigt, welcher Schlüssel genutzt wird. Ohne eigenen Schlüssel wird der von Jellyfin mitbenutzt.
  - Fehlende IDs findet der **Metadaten-Check**.
  - Der erste Abgleich läuft nach der nächtlichen Berechnung und braucht bei großen Bibliotheken mehrere Läufe.

### Diagnose

**Wofür ist der Schalter „Diagnose“?**
- Antwort: Für Fehler, die nur in einem Browser oder einer App auftreten (z. B. Abstürze der iOS-App, Player-Probleme, fehlende Jellyseerr-Treffer). Browser und Apps schreiben dann Skriptfehler und die letzten Schritte ins Serverlog.
- Einschalten: Dashboard → Plugins → Quallenkino → „Einstellungen“ → **„Diagnose: Fehler der Weboberfläche ins Serverlog schreiben“** → Speichern. Danach in der betroffenen App einmal neu laden, den Fehler auslösen und im Serverlog nach **„Quallenkino-Diagnose“** suchen.
- Datenschutz: Zugangsschlüssel und Suchbegriffe werden entfernt.
- Ausschalten: Denselben Schalter wieder aus und speichern. Die Diagnose ist nur für die Fehlersuche gedacht.

### Profile

**Ein Administrator muss in „Wer schaut?“ jedes Mal das Passwort eingeben.**
- Ursache: Gewollt. Ab 12.39.0 werden Administratoren nie im Browser gemerkt.
- Lösung: Für den Alltag ein eigenes Profil ohne Administratorrechte verwenden.

**„Dein Kinojahr“ zählt Titel, die nur von Hand als „gesehen“ markiert wurden.**
- Ursache: Jellyfin setzt beim Markieren das Datum der letzten Wiedergabe auf „jetzt“. Vor dem Abspiel-Journal ist das die einzige Quelle.
- Lösung: Ab 12.66.1 behoben. Fallen mehr als 3 Titel in dieselbe Minute, zählen sie nicht; die Fußnote nennt die Anzahl. Einzeln markierte Titel lassen sich nicht erkennen.

## Selbst bauen

**Veröffentlichen (ab 12.65.0):** Actions → „Release“ → *Run workflow* mit einem Kurztext. GitHub Actions baut und testet das Plugin, legt ein GitHub-Release mit dem ZIP an und trägt Version, Download-Adresse und Prüfsumme in `manifest.json` ein. Ältere Pakete liegen weiter unter `release/`.

**Voraussetzungen:** .NET 10.0 SDK, Git

```bash
git clone https://github.com/DrdotHouse2106/Quallenkino-Empfehlungen.git
cd Quallenkino-Empfehlungen

dotnet build -c Release   # Ausgabe: Jellyfin.Plugin.LocalRecs/bin/Release/net10.0/
dotnet test -c Release
```

## Datenquellen

Daten und Bilder: [TMDB](https://www.themoviedb.org). Dieses Produkt nutzt die TMDB-API, ist aber nicht von TMDB unterstützt oder zertifiziert.

Ähnliche Titel und persönliche Empfehlungen (optional): [Trakt](https://trakt.tv).

Logos der Welten (optional): [fanart.tv](https://fanart.tv).

## Unterstützen

Die Entwicklung kostet Zeit und Geld (Server, Testgeräte, KI-Werkzeuge). Wenn dir das Projekt gefällt, freue ich mich über eine kleine Spende:

[![Spenden via PayPal](https://img.shields.io/badge/Spenden-PayPal-0070ba?logo=paypal&logoColor=white)](https://paypal.me/DrdotHouse)

### 🎮 Auch eine Zocker-Ader?

Dann ist vielleicht mein anderes Projekt genau das Richtige für dich: **[ZockerDB](https://zockerdb.de)** –
deine Spielesammlung an einem Platz. Spiele, Konsolen und Zubehör erfassen (auch per Barcode-Scan mit
dem Handy), bewerten und verwalten, mit Preisverlauf, Editionen und PAL/USK-Angaben. Direkt auf
[zockerdb.de](https://zockerdb.de) nutzen oder als [ZockerDB Basis](https://github.com/DrdotHouse2106/ZockerDBBasis) auf dem eigenen Server hosten.

## Lizenz

GNU General Public License v3.0 – siehe [LICENSE.txt](LICENSE.txt). Ursprünglicher Autor: Roger Pharr ([rdpharr/jellyfin-plugin-localrecs](https://github.com/rdpharr/jellyfin-plugin-localrecs)).
