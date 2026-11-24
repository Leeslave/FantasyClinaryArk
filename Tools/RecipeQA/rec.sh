#!/bin/bash
# rec.sh "ID:파일이름" ... — 웹 빌드(Builds/RecipeLabWeb)를 헤드리스 크롬에서 자동 플레이로 녹화한다.
# 예: bash Tools/RecipeQA/rec.sh "C03:C03_고양이_맘마" "C06:C06_낫토밥"
# 결과: Recordings/recipes/{파일이름}.mp4, .log.txt(fps 기록), .chapters.txt, .timestamps.txt
# 필요: node, ffmpeg/ffprobe, C:/Program Files/Google/Chrome/Application/chrome.exe
cd "$(dirname "$0")/../.."
for p in "$@"; do
  id=${p%%:*}; name=${p#*:}
  REC_LIMIT_MIN=5 node Tools/RecipeQA/record.mjs Builds/RecipeLabWeb Recordings/recipes "$name" "autoplay&only=$id" > /dev/null 2>&1
  d=$(ffprobe -v error -show_entries format=duration -of csv=p=0 "Recordings/recipes/$name.mp4")
  f=$(grep "\[rec\] fps" "Recordings/recipes/$name.log.txt" | awk '{print $NF}' | sort -n | head -1)
  echo "$id 길이 ${d}s · 가장 낮은 fps $f"
done
