# bot.sh <project folder>
cd "$1"; "/c/Program Files/Unity/Hub/Editor/6000.3.30f1/Editor/Unity.exe" -batchmode -nographics -projectPath "$(cygpath -w "$PWD")" -executeMethod PlayBot.Run -logFile "$(cygpath -w "$PWD/bot.log")"; echo exit $?
grep -aE "error CS|^BOT|Exception" bot.log | sort -u
