# Vacuum the Sahara – Projektstand und Übergabe

Diese Datei ist für alle, die hier mitarbeiten, und für ihr Claude. **Bitte zuerst lesen und nach jeder größeren
Änderung aktualisieren** (Abschnitte „Stand“, „Offen“ und „Verlauf“).

Stand: 31.12.2026

## Worum es geht

Ein absurdes Incremental-Spiel in der Ego-Perspektive: Man saugt die komplette Sahara leer. Erst mit bloßen Händen, dann
mit Eimer, Staubsaugern und immer verrückteren Maschinen. Sand verkaufen, Upgrades kaufen, weitersaugen. Unter dem Sand
liegt ein riesiges Bild versteckt, das man nach und nach freilegt.

- Vorbild für Stil und Gefühl: „Put Out the Sun“. Lustige Figuren, einfacher Low-Poly-Stil, viel Quatsch.
- Ziel: Lachkick mit Freunden. **Echter Mehrspieler ist geplant, aber noch nicht gebaut.**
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

## Stand: Was fertig ist

**Grundspiel**
- Hauptmenü: Welten anlegen, fortsetzen und löschen, 6 Figuren zur Wahl, Einstellungen, Pause. Automatisches Speichern.
- Basis mit Garagen, Hauptgebäude, Verkaufsturm (mit der großen Prozent-Anzeige), Upgrade-Kiosk und Museum.
- Karte 1024 × 576 m mit Dünen, Bergen, Steinen und Kakteen. Der Sand ist überall wirklich abtragbar.
- 16 Sammelstufen von „Bare Hands“ bis „The Holy Vacuum“, in fünf Seltenheiten.
- Shop mit Fahrzeugen, Tuning, Sandpreis, Taschen, Schuhen, Robotern und Helfern.
- 4 Fahrzeuge: Trolley Turbo, The Big Comb, Professor Mole, Cow Abductor 9000 (UFO). Wer eins über 1 Minute irgendwo stehen
  lässt, findet es wieder in der Garage, der Sand im Tank bleibt drin.
- Der Shop geht Schritt für Schritt: erst der vorige Artikel der Reihe, dann genug Geld **und** genug saubere Wüste
  (`Need`, in Prozent). Fahrzeuge haben große Tanks und sind schnell, Tools saugen ähnlich stark.
- Riesenbild unter dem Sand: 1 m² ist 1 Pixel. Rund um die Basis liegt nur der orange Hintergrund.
- Finale: Kamerafahrt nach oben, bis das ganze Bild zu sehen ist.

**Zweite Runde (neun Wünsche)**
1. 98 eigene Sounds und Musik, Musik getrennt regelbar.
2. Freigelegte Steine zerspringen (Geld), Kakteen bekommen Gesicht und Schuhe und rennen weg, die 44 Berge niesen und
   werden platt. Vier Helfer, je zweimal trainierbar. Sie arbeiten **selbstständig in eigenen Ecken**, laufen dem Spieler nicht
   nach und machen Pause auf der Liege: Oma Gerda (saugt), Rocco Raccoon (sammelt Funde in die Kiste „Rocco's Loot“ an der
   Basis, mit E leeren), Sand Express (Kamel, trägt Sand zum Band), Boomer (sprengt im eigenen Steinbruch).
3. ~~Neues Fahrzeug: Sticky Ball~~ (auf Wunsch wieder entfernt, alte Spielstände bekommen 15 Mio. $ zurück).
4. Emote-Rad mit 8 Emotes.
5. Tastenbelegung unter Einstellungen, frei änderbar. Keine Tastenleiste mehr unten im Bild.
6. 24 verschiedene Funde und ein Museum mit beschrifteten Plätzen, in das man sie selbst stellt. +2 % Sandpreis pro Stück.
7. Inventarleiste mit 5 Plätzen.
8. Easter Egg: geheimes Casino im Hauptgebäude. Dreimal mit E an die Glastür klopfen. Live-Roulette mit Rot/Schwarz ×2,
   Grün ×36 und MAX-Knopf. Nur Spielgeld, faires Rad mit 37 Fächern. Die Tür soll im Spiel nicht verraten werden.
9. Vogelperspektive auf die eigene Wüste.

**Standardtasten:** WASD laufen, Shift rennen/Turbo, Leertaste springen/steigen, C sinken (UFO), linke Maustaste sammeln,
E benutzen, V Kamera, B halten für Emotes, P Wüste von oben, 1–5 oder Mausrad Inventar, ESC Menü.

## Offen

- **Echter Mehrspieler.** Der Menüknopf zeigt nur „Kommt bald!“. Roulette und Emotes sind so gebaut, dass später andere
  zuschauen können. Netzwerkcode gibt es noch keinen.
- Rückmeldung nach echtem Spielen fehlt: Lautstärke und Klang der Sounds (bisher nur technisch geprüft, nicht angehört),
  Preise, Spielgefühl.
- Spielzeit: Der Testbot braucht 4,4 Stunden, ein langsamer Bot 4,9. Das letzte Upgrade kommt nach knapp 3 Stunden. Noch hat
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
| `Machine`, `Robots`, `Helpers` | Fahrzeuge, Putzroboter, Helfer |
| `Scenery`, `Mountains` | Steine, Kakteen, Gras und was beim Freilegen passiert |
| `Finds`, `Museum`, `Hotbar`, `Icons` | Funde, Museum, Inventarleiste, Symbole |
| `Basecamp`, `Build`, `Kit` | Basis und Hilfen zum Bauen aus Code |
| `Casino` | Geheimtür und Roulette |
| `EmoteWheel`, `BirdView`, `Finale` | Emote-Menü, Vogelperspektive, Ende |
| `Hud`, `MainMenu`, `Keys` | Anzeige, Menüs, Tastenbelegung |
| `Sfx` | alle Sounds und Musik |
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
- Geld ist `long`. Neue Felder in `World` (in `Worlds.cs`) brauchen einen sinnvollen Standardwert für alte Dateien.
- Helfer werden als `"Name 1"`, `"Name 2"`, `"Name 3"` gespeichert. Artikelnamen deshalb nicht umbenennen.
- Eine `Canvas` gehört auf ein eigenes Objekt: Sie verschiebt das Objekt, auf dem sie sitzt, samt allem darunter.
- Schrift in Blender-Modellen über die Funktion `T()` aus `Base/Source~/base.py`, sonst zeigen Buchstaben nach innen.

- Preise und Grenzen (`Price`, `Need` in `Tools.cs`, `Machine.cs`, `Upgrades.cs`) hängen zusammen. Wer Saugleistung, Tank oder
  Radius ändert, sollte danach den Bot laufen lassen. Mit `BOT_PLAN=1` rechnet er passende Preise aus (siehe README dort).
- UFO und „The Holy Vacuum“ sind absichtlich fast gleich stark. Kleine Änderungen am UFO-Tank kippen das.

## Testen

Automatische Tests und ein Bot, der das ganze Spiel durchspielt, liegen in `Tools/SmokeTest/` (Anleitung im README dort).
**Nie in diesem Projekt ausführen, immer in einer Kopie:** Der Test löscht Welten und baut die Szene neu.
Teile: `menu`, `game`, `old`, `pic`, `fun`, `fun2`.

## Verlauf

- 30.12.2026: Idee, erster Aufbau, Basis, Figuren, Shop, Fahrzeuge, Hauptmenü.
- 31.12.2026: Riesenbild unter dem Sand, abwechslungsreiche Landschaft, Finale.
- 31.12.2026: Die neun Wünsche (siehe oben), alle Testteile bestanden.
- 31.12.2026: Umzug in dieses Repo.
- 31.12.2026: Neue Balance mit Prozent-Grenzen, Helfer und Fahrzeuge neu modelliert, Helfer selbstständig mit Pausen, Fahrzeuge
  fahren nach 1 Minute heim, Sticky Ball und die Prozent-Anzeige oben links entfernt.
