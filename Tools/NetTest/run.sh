# Startet drei Spiele auf einem Rechner: Host, Gast und einen, der später dazukommt. Ergebnis: Net/<rolle>.txt und Bilder.
cd "$(dirname "$0")"; rm -rf Net; mkdir Net; D="$(cygpath -w "$PWD/Net")"
E="../../Build/VTS.exe"; PIDS=""
for r in host guest late; do "$E" ${NET_FLAGS} -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$D\\$r.log" -nettest $r "$D" & PIDS="$PIDS $!"; done
for p in $PIDS; do wait $p; echo "exit $?"; done
for r in host guest late; do echo "== $r"; cat Net/$r.txt; done
