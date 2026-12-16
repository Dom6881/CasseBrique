#!/bin/bash
# Build + test complet pour une branche CasseBrique.
# Usage: ./tools/build-and-test.sh
# Prérequis: Unity fermé (pas de lock sur le projet).
set -e

UNITY="/c/Program Files/Unity/Hub/Editor/6000.6.12f1/Editor/Unity.exe"
PROJECT="/c/Users/Dom/Projects/CasseBrique"

cd "$PROJECT"

echo "=== 1/3 Régénération de la scène ==="
"$UNITY" -batchmode -nographics -quit -projectPath . -executeMethod Etape2SceneBuilder.Build -logFile SceneRegen.txt
echo "✅ Scène régénérée"

echo "=== 2/3 Build Windows ==="
"$UNITY" -batchmode -nographics -quit -projectPath . -executeMethod BuildPlayerScript.Build -logFile BuildFinal.txt
echo "✅ Build OK -> Builds/CasseBrique.exe"

echo "=== 3/3 Tests QA headless (DiagRunner) ==="
"$UNITY" -batchmode -nographics -quit -projectPath . -executeMethod DiagRunner.RunAll -logFile DiagFinal.txt
RESULT=$?

echo ""
echo "=== RÉSULTAT ==="
grep -E "\[DiagRunner\] (✅|❌|Résultat)" DiagFinal.txt || cat DiagFinal.txt | tail -20
echo ""
echo "Build: Builds/CasseBrique.exe ($(stat -c%s Builds/CasseBrique.exe 2>/dev/null || echo '?') octets)"
exit $RESULT
