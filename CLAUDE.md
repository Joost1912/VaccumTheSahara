# Vacuum the Sahara – Projektstand und Übergabe

Diese Datei ist für alle, die hier mitarbeiten, und für ihr Claude. **Bitte zuerst lesen und nach jeder größeren
Änderung aktualisieren** (Abschnitte „Stand“, „Offen“ und „Verlauf“).

Stand: 02.01.2027

## Worum es geht

Ein absurdes Incremental-Spiel in der Ego-Perspektive: Man saugt die komplette Sahara leer. Erst mit bloßen Händen, dann
mit Eimer, Staubsaugern und immer verrückteren Maschinen. Sand verkaufen, Upgrades kaufen, weitersaugen. Unter dem Sand
liegt ein riesiges Bild versteckt, das man nach und nach freilegt.

- Vorbild für Stil und Gefühl: „Put Out the Sun“. Lustige Figuren, einfacher Low-Poly-Stil, viel Quatsch.
- Ziel: Lachkick mit Freunden. Mehrspieler für bis zu 8 Leute ist eingebaut (siehe unten).
- Spielzeit: etwa 4–5 Stunden für eine Person, mit etwas Neuem alle paar Minuten.

## Regeln für die Arbeit

- Gearbeitet wird **nur in diesem Repo**. Der Ordner heißt `VaccumTheSahara` (Tippfehler im Repo-Namen), das Spiel
  heißt „Vacuum the Sahara“.
- Antworten an das Team auf Deutsch, locker. Texte **im Spiel** (HUD, Shop, Toasts) sind Englisch, das **Hauptmenü** ist
  Deutsch.
- Referenzbilder vom Team genau befolgen, keine allgemeinen Ersatz-Designs erfinden.
- Lieber verrückte neue Maschinen als langweilige Prozent-Upgrades.
- Nur eigene oder lizenzfreie Inhalte. Herkunft immer in `Assets/Sahara/Art/LICENSES.md` eintragen.
- Alte Spielstände müssen weiter laden.
- Unity legt zu jeder Datei eine `.meta` an. Die gehört immer mit in den Commit.
- Nicht zu zweit gleichzeitig dieselbe Datei ändern, vor allem nicht `Sahara.unity`, Prefabs und Materialien. Vor der
  Arbeit pullen, danach pushen.

## Starten

1. Unity **6000.3.30f1** (Unity 6.3 LTS), URP 17.3, neues Input System.
2. Repo-Ordner in Unity Hub hinzufügen. Beim ersten Öffnen baut Unity `Library/` neu auf, das dauert ein paar Minuten.
3. Szene `Assets/Sahara/Sahara.unity` öffnen und Play drücken.

Spielstände liegen nicht im Repo, sondern bei jedem lokal:
`%USERPROFILE%\AppData\LocalLow\DefaultCompany\VacuumTheSahara\Worlds` (`<id>.world` und `.bak`).

## Claude mit Unity verbinden (MCP)

Das Plugin „MCP for Unity“ (CoplayDev, MIT-Lizenz, fest auf v10.4.1) steht in `Packages/manifest.json` und wird beim Öffnen
automatisch geladen. Damit kann Claude die Konsole lesen, die Szene ansehen und den Editor bedienen. Jeder richtet einmalig ein:

1. `uv` installieren. Dann im Repo-Ordner in **Git Bash** (PowerShell verschluckt das `--`):
   `claude mcp add unity --scope local -e DISABLE_TELEMETRY=true -- uvx --from mcpforunityserver==10.4.1 mcp-for-unity --transport stdio`
2. In Unity `Window > MCP for Unity > Toggle MCP Window`: Transport auf **Stdio**, dann **Start Session**.
3. Eine neue Claude-Sitzung starten.

Plugin und Server müssen dieselbe Version haben, also immer beide zusammen aktualisieren.

## Stand: Was fertig ist

**Grundspiel**
- Hauptmenü: Welten anlegen, fortsetzen und löschen, 6 Figuren zur Wahl, Einstellungen, Pause. Automatisches Speichern.
- Basis mit Garagen, Hauptgebäude, Verkaufsturm (mit der großen Prozent-Anzeige), Upgrade-Kiosk und Museum.
- Karte 1024 × 576 m mit Dünen, Bergen, Steinen und Kakteen. Der Sand ist überall wirklich abtragbar.
- 16 Sammelstufen von „Bare Hands“ bis „The Holy Vacuum“, in fünf Seltenheiten.
- Shop mit Fahrzeugen, Tuning, Sandpreis, Taschen, Schuhen, Robotern und Helfern.
- 4 Fahrzeuge, alle mit eigener Aufgabe:
  - **Sand Flea:** schneller Buggy, erst nur zum Fahren (kein Tank, sammelt nichts). Später kann man ihm ein Sauggeschütz aufs Dach kaufen, siehe fünfte Runde.
  - **The Big Comb:** Erntemaschine mit breiter Walze, 350.000 L Tank.
  - **Big Bertha:** LKW zum Hinstellen. Sammelt nichts selbst, ist das Zwischenlager: Hinten mit E Sand einladen, vorne einsteigen und
    zum Band fahren. Wer mit einem anderen Fahrzeug vorbeifährt, lädt automatisch um. Fährt als Einziger nie allein heim.
  - **Cow Abductor 9000:** UFO mit Saugstrahl.
- Buggy, Erntemaschine und UFO stehen nach 5 Minuten ohne Fahrer wieder in der Garage, der Sand im Tank bleibt drin.
- Der Shop geht Schritt für Schritt: erst der vorige Artikel der Reihe, dann genug Geld **und** genug saubere Wüste
  (`Need`, in Prozent). Fahrzeuge haben große Tanks und sind schnell, Tools saugen ähnlich stark.
- Riesenbild unter dem Sand: 1 m² ist 1 Pixel. Rund um die Basis liegt nur der orange Hintergrund.
- Finale: Kamerafahrt nach oben, bis das ganze Bild zu sehen ist.

**Zweite Runde (neun Wünsche)**
1. 103 eigene Sounds und Musik, Musik getrennt regelbar.
2. Freigelegte Steine zerspringen (Geld), Kakteen bekommen Gesicht und Schuhe und rennen weg, die 44 Berge niesen und
   werden platt. Drei Helfer, je zweimal trainierbar. Sie arbeiten **selbstständig in eigenen Ecken**, laufen dem Spieler nicht
   nach und machen Pause auf der Liege: Gerda (saugt), Sand Express (Kamel, trägt Sand zum Band), Boomer (sprengt im eigenen
   Steinbruch). Im Shop kann man sie mit RENAME umtaufen, der Name schwebt über dem Kopf.
3. ~~Neues Fahrzeug: Sticky Ball~~ (auf Wunsch wieder entfernt, alte Spielstände bekommen 15 Mio. $ zurück).
4. Emote-Rad mit 8 Emotes.
5. Tastenbelegung unter Einstellungen, frei änderbar. Keine Tastenleiste mehr unten im Bild.
6. 24 verschiedene Funde, **jeder nur ein einziges Mal auf der Karte**, und ein Museum mit beschrifteten Plätzen, in das man sie
   selbst stellt. Reines Sammeln nebenbei: kein Geld, keine Prozente, kein Verkauf. Leere Plätze verraten grob, wo der Fund liegt.
7. Inventarleiste mit 5 Plätzen.
8. Easter Egg: geheimes Casino im Hauptgebäude. Dreimal mit E an die Glastür klopfen. Live-Roulette mit Rot/Schwarz ×2,
   Grün ×36 und MAX-Knopf. Nur Spielgeld, faires Rad mit 37 Fächern. Die Tür soll im Spiel nicht verraten werden.
9. Vogelperspektive auf die eigene Wüste.

**Standardtasten:** WASD laufen, Shift rennen/Turbo, Leertaste springen/steigen, C sinken (UFO), linke Maustaste sammeln,
E benutzen, V Kamera, B halten für Emotes, P Wüste von oben, TAB halten für die Statistik, 1–5 oder Mausrad Inventar, ESC Menü.

**Dritte Runde (Liste nach dem ersten gemeinsamen Spielen, 01.01.2027)**
- Meldungen in der Mitte sind kleiner.
- Unter dem Geld steht „robots and helpers: +$X per second“. Das Geld, das „von allein“ kommt, war kein Fehler: Roboter und Helfer
  verkaufen ihren Sand selbst.
- Am Verkaufsband kann niemand graben (`AtBelt` im `PlayerController`), sonst könnte man dort stehen bleiben und endlos verkaufen.
- Fahrzeuge und Helfer neu modelliert, im Stil der Basis (Creme, Orange, Dunkelgrau).
- Entfernt: Trolley Turbo, Professor Mole, Rocco Raccoon samt Kiste, Souvenirladen im Museum, +2 % pro Fund.

**Vierte Runde (neue Waffen, 01.01.2027)**
- Alle 15 Sammelstufen nach den Händen neu modelliert, eigenes Set `Art/Tools`. Sie sollen **absichtlich nicht** wie die Basis aussehen: jede hat ihren
  eigenen Stil (Spielzeugeimer, Elefant, Oktopus mit Kapitänsmütze, Hai, Mars-Portal ...).
- Drei Stufen saugen nicht, sondern greifen an (`Attack` in `Tools.cs`, Bewegung und Auslösen in `PlayerController.cs`, Wirkung in `Attacks.cs`). Der Sand fliegt
  danach in die eigene Tasche. Die erste Fassung (Hühner-Bazooka, Hammer zum Ausholen, Laserpointer mit Katzenpfote) fand das Team schlecht: klicken und
  zuschauen macht keinen Spaß. Deshalb **bewegen alle drei jetzt den Spieler selbst**:
  - **Pogo of Doom** (Epic, Stufe 7): halten zum Hüpfen, jeder Sprung geht höher, jede Landung sprengt einen Krater. In der Luft loslassen = Sturzflug.
  - **Hammer of Oops** (Legendary, Stufe 12): halten und mit dem Hammer immer schneller im Kreis wirbeln, dabei herumlaufen. Loslassen = großer Schlag mit Schockwelle.
  - **Tuba of Doom** (Mythic, Stufe 13): bläst eine Sandwelle 32 m weit durch die Wüste. Rückstoß, und wer nach unten bläst, fliegt hoch.
  - Mitspieler, die im Weg stehen, werden durch die Luft geschleudert (`PlayerController.Shove`).
- Gespeichert wird nur die Nummer der Stufe. Wer eine ersetzte Waffe schon hatte, hat jetzt automatisch die neue.

**Fünfte Runde (Statistik und Buggy-Geschütz, 02.01.2027)**
- **TAB halten** zeigt, wer wie viel Sand gesammelt hat, wer am meisten Geld eingebracht hat (selbst am Band verkaufter Sand) und wer beim Roulette am
  meisten verloren hat. Steht in der Welt (`Tally` in `Worlds.cs`: `World.Mine` für den Host, `Guest.Tally` für Gäste), auch für Leute, die gerade nicht da
  sind. Gezählt wird ab dieser Version. Die Roulette-Spalte erscheint erst, wenn jemand gespielt hat, damit die Tafel das Casino nicht verrät.
- **Buggy-Geschütz** (Shop: BUGGY TURRET, drei Stufen): Roof Sucker (250.000 $, ab 0,5 %), Double Trouble (4 Mio. $, ab 3 %), Dune Gobbler (20 Mio. $, ab
  10 %). Einer fährt, einer steht oben und saugt, der Tank gehört dem Buggy. E steigt auf den freien Platz, Leertaste wechselt zwischen Lenkrad und
  Geschütz. Allein geht es auch, aber nur im Stehen. Absichtlich nicht stärker als zwei Leute mit guten Waffen, dafür viel schneller am Band.
- Der Fahrer verkauft den Tank und bekommt das Geld in der Statistik, der Schütze bekommt den Sand.

**Mehrspieler**
- Hauptmenü > Multiplayer: „Spiel hosten“ oder den 6-stelligen Code vom Host eintippen und „Beitreten“. Der Code steht beim Host im
  Pausenmenü. Eine laufende Welt öffnet man im Pausenmenü mit „Für Freunde öffnen“. Einsteigen geht jederzeit.
- Der Host besitzt Welt, Geld und Spielstand. Das Geld ist eine gemeinsame Kasse, Tools und Taschen gehören jedem selbst und
  werden pro Gast in der Welt des Hosts gespeichert (`World.Guests`). Gäste speichern die Welt nie bei sich.
- Läuft komplett über Steam (Paket Steamworks.NET, MIT, fest auf 2025.165.0): Der Code steckt in einer Steam-Lobby, die Daten gehen
  direkt oder über Valves Server. Kein Port, keine IP, kein VPN. Steam muss laufen, jeder braucht einen eigenen Account.
- Bis es eine eigene Steam-App gibt, läuft das Spiel als Valves Test-App „Spacewar“ (480). Später nur `Steam.App` in `Steam.cs` ändern.
- Den LKW können alle zusammen beladen, Helfernamen gelten für alle.
- Wer geht, gibt seine Funde ans Museum, damit keiner verloren ist.
- Alle brauchen dieselbe Spielversion. Im Mehrspieler hält die Pause die Zeit nicht an.

## Offen

- Mehrspieler: Am 01.01.2027 haben zwei Leute an zwei Rechnern etwa 1,5 Stunden zusammen gespielt, es lief. Mehr als zwei Leute sind nur
  auf einem Rechner getestet.
- Steam-Einladungen sind gebaut, aber ungetestet. Solange das Spiel als „Spacewar“ läuft, muss es beim Annehmen schon offen sein, sonst
  startet Steam das echte Spacewar. Der Knopf „Einladen“ erscheint nur, wenn Steams Overlay im Spiel läuft.
- Für Steam braucht das Team ein Steamworks-Konto und eine eigene App-Nummer. Kein Rauswerfen von Mitspielern bisher.
- Rückmeldung nach echtem Spielen fehlt: Lautstärke und Klang der Sounds (bisher nur technisch geprüft, nicht angehört),
  Preise, Spielgefühl.
- Spielzeit: Der Testbot braucht 4,0 Stunden und holt 67 % des Sands mit Fahrzeugen. Das letzte Upgrade kommt nach knapp 3 Stunden. Noch hat
  kein Mensch das Spiel mit diesen Zahlen ganz durchgespielt.
- Falls es mal in einen Store soll: Simuliertes Glücksspiel kann die Altersfreigabe beeinflussen.

## Aufbau des Codes

In der Szene steht nur ein Objekt mit `SaharaGame`. Alles andere wird beim Start aus Code gebaut. Alles liegt im Namespace
`Sahara` unter `Assets/Sahara/`.

| Datei in `Scripts/` | Aufgabe |
| --- | --- |
| `SaharaGame` | Startpunkt, baut alles auf, Speichern und Laden |
| `Terrain`, `SandField` | Boden, Sandtiefe am Anfang, Raster mit abtragbarem Sand, Kacheln |
| `PlayerController`, `Arms`, `Hose` | Spieler, Kameras, Sammeln, Geld, sichtbare Hände |
| `Mascot` | die 6 Figuren mit Animationen und Emotes |
| `Tools`, `Upgrades`, `UpgradeMenu` | Sammelstufen, alle Kaufartikel und Preise, Shop-Oberfläche |
| `Attacks` | Krater, Schockwelle und Sandwelle der drei Angriffswaffen |
| `Machine`, `Robots`, `Helpers` | Fahrzeuge, Putzroboter, Helfer |
| `Scenery`, `Mountains` | Steine, Kakteen, Gras und was beim Freilegen passiert |
| `Finds`, `Museum`, `Hotbar`, `Icons` | Funde, Museum, Inventarleiste, Symbole |
| `Basecamp`, `Build`, `Kit` | Basis und Hilfen zum Bauen aus Code |
| `Casino` | Geheimtür und Roulette |
| `EmoteWheel`, `BirdView`, `Finale` | Emote-Menü, Vogelperspektive, Ende |
| `Hud`, `MainMenu`, `Keys` | Anzeige, Menüs, Tastenbelegung |
| `Sfx` | alle Sounds und Musik |
| `Net` | Mehrspieler: hosten, beitreten, alles abgleichen |
| `Steam` | Steam starten, Code und Lobby, Einladungen, Verbindungen annehmen und aufbauen |
| `Scoreboard` | Statistik-Tafel auf TAB |
| `Link` | eine Verbindung über Steam, Nachrichtentypen |
| `Friend` | Figur und Namensschild der Mitspieler |
| `Worlds` | Dateiformat der Spielstände, Einstellungen |

- **Modelle:** mit Blender-Skripten gebaut, in `Art/<Set>/Source~/*.py` (Unity ignoriert Ordner mit `~`). Ergebnis ist
  `<set>.fbx` plus `<set>.txt` mit den Materialwerten. Danach in Unity `Sahara > Rebuild Art` (`Editor/ArtBaker.cs`), das
  erzeugt die Prefabs in `Resources/<Set>/`. Blender-Aufruf: `blender -b --factory-startup -P <skript>.py -- <Zielordner>`.
- **Sounds:** mit `Art/Fun/Source~/sounds.py` (Python und numpy) erzeugt, liegen in `Resources/Sounds/`.
- **Bild unter dem Sand:** `Resources/Picture/ground.bytes` ist ein PNG mit genau 1024 × 576 Pixeln. Kopie:
  `Tools/ground-picture.png`.
- **Alles ausprobieren:** im Play-Modus `Sahara > Test Mode: Money and Open Shop (while playing)`. Gibt 10 Mrd. $ und öffnet den
  Shop ohne Prozent-Grenzen, gilt dauerhaft für diese Welt (`World.Free`).
- **Finale ansehen, ohne alles zu saugen:** im Play-Modus `Sahara > Preview Finale (while playing)`.

## Vorsicht

- `DuneHeight` in `Terrain.cs` und die Nummern und Positionen der Funde nicht ändern, sonst passen alte Spielstände nicht.
- Alte Spielstände bringt `Modernize` in `SaharaGame.cs` beim Laden auf den neuen Stand: Geld zurück für Entferntes, Trolley → Sand Flea,
  Mole → Big Bertha, doppelte Funde weg, Roccos Kiste und die Taschen der Gäste ins Museum. Diese Funktion nicht ausdünnen.
- Geld ist `long`. Neue Felder in `World` (in `Worlds.cs`) brauchen einen sinnvollen Standardwert für alte Dateien.
- Helfer werden als `"Name 1"`, `"Name 2"`, `"Name 3"` gespeichert. Artikelnamen deshalb nicht umbenennen.
- Wer Nachrichten in `Net.cs`/`Link.cs` ändert, muss `Net.Protocol` erhöhen, sonst reden zwei Versionen aneinander vorbei.
- Was die Welt verändert (Sand, Geld, Funde, Fahrzeuge, LKW-Ladung, Helfernamen, Käufe), muss auch über `Net` laufen, sonst sehen es die Mitspieler nicht.
- Eine `Canvas` gehört auf ein eigenes Objekt: Sie verschiebt das Objekt, auf dem sie sitzt, samt allem darunter.
- Schrift in Blender-Modellen über die Funktion `T()` aus `Base/Source~/base.py`, sonst zeigen Buchstaben nach innen.

- Preise und Grenzen (`Price`, `Need` in `Tools.cs`, `Machine.cs`, `Upgrades.cs`) hängen zusammen. Wer Saugleistung, Tank oder
  Radius ändert, sollte danach den Bot laufen lassen. Mit `BOT_PLAN=1` rechnet er passende Preise aus (siehe README dort).
- Bei einer Attacke gräbt nur der, der sie auslöst (`PlayerController.Bite`). Die Mitspieler sehen nur die Show (`Msg.Strike`), die Löcher kommen wie immer als `Msg.Digs`.
- Wer am Geschütz steht, sagt jeder selbst über `Look.Gunning`. `Machine.Driver` ist nur der Fahrer, und nur ihm (oder dem Host) gehört die Ladung: Der Schütze liefert über
  `Net.Fill`. „Ist das Fahrzeug besetzt?“ immer mit `Machine.Busy` fragen, nicht nur mit `Driver`.
- `Standalone: STEAMWORKS_NET` in `ProjectSettings.asset` nicht entfernen. Fehlt es, trägt das Steam-Paket es bei jedem Play nach, Unity lädt mitten im
  Spiel neu, und danach hängt alles mit tausenden Fehlern. `Editor/PlayGuard.cs` verhindert das Neuladen während des Spielens zusätzlich.
- UFO und „The Holy Vacuum“ sind absichtlich fast gleich stark. Kleine Änderungen am UFO-Tank kippen das.

## Testen

Automatische Tests und ein Bot, der das ganze Spiel durchspielt, liegen in `Tools/SmokeTest/` (Anleitung im README dort).
**Nie in diesem Projekt ausführen, immer in einer Kopie:** Der Test löscht Welten und baut die Szene neu.
Teile: `menu`, `game`, `turret`, `old`, `pic`, `fun`, `fun2`.

Der Mehrspieler-Test liegt in `Tools/NetTest/`: drei Spiele auf einem Rechner, ebenfalls nur in einer Kopie. Steam muss dafür laufen.

## Verlauf

- 30.12.2026: Idee, erster Aufbau, Basis, Figuren, Shop, Fahrzeuge, Hauptmenü.
- 31.12.2026: Riesenbild unter dem Sand, abwechslungsreiche Landschaft, Finale.
- 31.12.2026: Die neun Wünsche (siehe oben), alle Testteile bestanden.
- 31.12.2026: Umzug in dieses Repo.
- 31.12.2026: Neue Balance mit Prozent-Grenzen, Helfer und Fahrzeuge neu modelliert, Helfer selbstständig mit Pausen, Fahrzeuge
  fahren nach 1 Minute heim, Sticky Ball und die Prozent-Anzeige oben links entfernt.
- 01.01.2027: Unity-MCP-Plugin eingebaut, Claude kann direkt mit dem Unity-Editor reden.
- 01.01.2027: Mehrspieler über Steam mit Code eingebaut (Host und bis zu 7 Gäste), mit Test in `Tools/NetTest/`. Alle alten Testteile bestanden.
- 01.01.2027: Erstes gemeinsames Spielen, danach die dritte Runde (siehe oben): Buggy und LKW, neue Modelle, einmalige Funde, umbenennbare
  Helfer, kein Graben am Band. `Net.Protocol` ist jetzt 3.
- 01.01.2027: Vierte Runde (siehe oben): alle Waffen neu modelliert, drei davon mit eigener Attacke. `Net.Protocol` ist jetzt 4. Alle Testteile, der Bot (4,0 Stunden) und der Mehrspieler-Test bestanden.
- 01.01.2027: Chicken Bazooka und Laser Pointer raus, dafür Pogo of Doom und Tuba of Doom, der Hammer wirbelt jetzt. The Big Comb: 350.000 L Tank (vorher 150.000), schneller und stärker. Fahrzeuge fahren erst nach 5 Minuten heim. Alle Testteile, Bot und Mehrspieler-Test bestanden.
- 02.01.2027: Fünfte Runde (siehe oben): Statistik auf TAB und Sauggeschütz für den Buggy. `Net.Protocol` ist jetzt 5, alle brauchen also die neue Version. Alle Testteile, Bot und Mehrspieler-Test bestanden.
