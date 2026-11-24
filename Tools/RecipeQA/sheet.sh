#!/bin/bash
# sheet.sh OUT.png COLS SCALE frame1.png frame2.png ... — tiles frames into a grid (nearest-neighbour upscale).
out=$1; cols=$2; scale=$3; shift 3
n=$#
args=(); for f in "$@"; do args+=(-i "$f"); done
layout=""
for ((i=0;i<n;i++)); do
  x=$(( (i % cols) * 320 )); y=$(( (i / cols) * 180 ))
  layout+="${x}_${y}|"
done
layout=${layout%|}
inputs=""; for ((i=0;i<n;i++)); do inputs+="[$i]"; done
ffmpeg -v error -y "${args[@]}" -filter_complex "${inputs}xstack=inputs=$n:layout=$layout:fill=black,scale=iw*$scale:ih*$scale:flags=neighbor" "$out"
