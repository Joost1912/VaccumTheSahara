# Beendet das Spiel mehrfach in verschiedenen Lagen und zeigt die Exit-Codes. 0 = sauber, 139 = abgestuerzt.
cd "$(dirname "$0")"; mkdir -p Quit; D="$(cygpath -w "$PWD/Quit")"
one(){ ../../Build/VTS.exe -screen-fullscreen 0 -screen-width 640 -screen-height 360 -logFile "$D\\$1.log" -nettest $1 "$D" >/dev/null 2>&1; echo "$1 exit $?"; }
for i in 1 2; do one quit_host_$i & (sleep 4; one quit_join_$i) & one quit_solo_$i & one quit_menu_$i & wait; done | sort
