# Baut in der Projektkopie das Testspiel nach Build/. Aufruf aus der Kopie: bash Tools/NetTest/build.sh
cd "$(dirname "$0")/../.."; P="$(cygpath -m "$PWD")"
"/c/Program Files/Unity/Hub/Editor/6000.3.30f1/Editor/Unity.exe" -batchmode -nographics -projectPath "$P" -executeMethod NetBuild.Run -logFile "$P/build.log"; echo exit $?
grep -E "error CS|NETBUILD" build.log | sort -u | head -40
