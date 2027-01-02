# Mehrspieler-Test

Startet drei echte Spiele auf einem Rechner (Host, Gast, Nachzügler) und vergleicht, ob alle dasselbe sehen: Sand, Geld, Käufe,
Fahrzeuge, LKW beladen, Buggy zu zweit (Fahrer und Geschütz), Statistik, Helfer umbenennen, Funde, Museum, Berge, Roulette, Finale, Verlassen und Wiederkommen.

**Nur in einer Kopie des Projekts ausführen:** Der Test löscht alle Welten des Spiels, das er startet.

1. Projektordner (`Assets`, `Packages`, `ProjectSettings`, `Tools`) kopieren, zum Beispiel nach `C:/Temp/VTSNetTest`.
2. In der Kopie in `ProjectSettings/ProjectSettings.asset` den `productName` in `VTSTest` ändern. So bleiben die echten Spielstände in Ruhe.
3. `NetTest.cs` nach `Assets/Sahara/Scripts/` und `NetBuild.cs` nach `Assets/Sahara/Editor/` der Kopie legen.
4. In Git Bash in der Kopie bauen: `bash Tools/NetTest/build.sh`
5. Steam starten und anmelden. In Git Bash `Tools/NetTest/run.sh` starten. Dauert etwa zwei Minuten. Am Ende steht bei jedem `ALL GOOD` oder `FAILS n`. Mit `NET_FLAGS=-batchmode` davor laufen die drei Spiele ohne Fenster (dann gibt es keine Bilder).

`quit.sh` prüft, ob sich das Spiel sauber beendet (Exit-Code 0). Am 01.01.2027 stürzte ein Test-Build beim Beenden in
`D3D12Core.dll` ab (Code 139), nachdem alles gespeichert war. Ein zweiter Build mit demselben Spielcode tat das nicht, und mit
`-force-d3d11` passierte es auch nicht. Die Ursache steckt in den Daten des einen Builds und ist nicht weiter geklärt.

Die drei Spiele finden sich über eine echte Steam-Lobby mit Code. Die Daten laufen dabei direkt über den eigenen Rechner
(`Steam.Loopback`), weil ein Steam-Account sich nicht selbst anrufen kann. Den echten Weg über Valves Server prüft `p2p.sh`: Dort spielt
ein anonymer Steam-Server den Gast.

Frische Kopie: In `ProjectSettings.asset` unter `scriptingDefineSymbols` muss `Standalone: STEAMWORKS_NET` stehen. Sonst trägt das
Steam-Paket es mitten im Test nach, Unity kompiliert neu, und der Test hängt.
