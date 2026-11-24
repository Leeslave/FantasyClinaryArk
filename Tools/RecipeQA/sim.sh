#!/bin/bash
# sim.sh ID... — 레시피 시뮬레이션(전 레시피 자동 플레이 + 블라인드 입력)을 돌리고, 컴파일 오류와 지정한 레시피의
# 결과를 출력하고, 각 레시피의 단계 끝 화면 + 결과 화면을 한 장(Logs/RecipeLab/review/{id}_ends.png)으로 묶는다.
# 저장소 루트에서 실행: bash Tools/RecipeQA/sim.sh C03 C06
cd "$(dirname "$0")/../.."
UNITY="${UNITY:-/c/Program Files/Unity/Hub/Editor/6000.3.8f1/Editor/Unity.exe}"
L=Logs/RecipeLab; OUT=$L/review; mkdir -p $OUT
for id in "$@"; do rm -f $L/RecipeLab_film_${id}_*; done
start=$(date +%s)
"$UNITY" -batchmode -quit -projectPath . -executeMethod FantasyClinaryArk.EditorTools.RecipeLabSceneBuilder.SimulateFromCommandLine -logFile Logs/sim.log
echo "exit $? in $(( $(date +%s) - start ))s"
grep -E "error CS" Logs/sim.log | sort -u | head -20
head -1 $L/RecipeLabPlaytest.txt
grep "RESULT CARD" $L/RecipeLabPlaytest.txt | head
for id in "$@"; do
  grep -n "^$id " -A13 $L/RecipeLabPlaytest.txt | grep -v "result:"
  n=$(ls $L/RecipeLab_film_${id}_*_end.png 2>/dev/null | wc -l)
  files=(); for ((i=1;i<=n;i++)); do files+=($L/RecipeLab_film_${id}_${i}_end.png); done
  [ $n -gt 0 ] && bash Tools/RecipeQA/sheet.sh $OUT/${id}_ends.png 4 2 "${files[@]}" $L/RecipeLab_play_${id}_result.png
  # 동작 중간 화면까지 모두 모은 검수용 한 장 (1배)
  mids=$(ls $L/RecipeLab_film_${id}_* 2>/dev/null | grep -v end)
  [ -n "$mids" ] && bash Tools/RecipeQA/sheet.sh $OUT/${id}_mid.png 4 1 $mids
done
