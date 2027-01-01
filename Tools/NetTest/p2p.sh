# Prüft den echten Weg durch das Steam-Netz: ein Host und ein anonymer Steam-Server als Gast, in zwei Programmen. Steam muss laufen.
cd "$(dirname "$0")"; rm -rf P2P; mkdir P2P; D="$(cygpath -m "$PWD/P2P")"
for r in p2p_host p2p_guest; do timeout 100 ../../Build/VTS.exe -screen-fullscreen 0 -screen-width 640 -screen-height 360 -logFile "$D/$r.log" -nettest $r "$D" >/dev/null 2>&1 & done; wait
for r in p2p_host p2p_guest; do echo "== $r"; cat P2P/$r.txt; done; grep -iE "Ping:|relay|primary|route" P2P/how.txt | sed -E 's/[0-9]+\.[0-9]+\.[0-9]+\.[0-9]+/x.x.x.x/g'
