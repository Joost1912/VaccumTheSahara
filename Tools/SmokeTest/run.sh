cd "$(dirname "$0")"; rm -f Shots/*.jpg Shots/*.png
"/c/Program Files/Unity/Hub/Editor/6000.3.30f1/Editor/Unity.exe" -batchmode -projectPath "$(cygpath -w "$PWD")" -executeMethod SmokeTest.Run -logFile "$(cygpath -w "$PWD/run.log")"; echo exit $?
grep -E "error CS|SMOKE|Model part|Exception|Shader error" run.log | sort -u; ls Shots | tr '\n' ' '
