"""find_result.py Gate이름 ID:파일이름 ... — 녹화 끝부분에서 결과 카드가 다 뜬 프레임을 찾아
Docs/RecipeQuality/evidence/{ID}_web_result.png 로 저장하고, 네 장을 모은 {Gate이름}_web_results.png 를 만든다.
예: python Tools/RecipeQA/find_result.py Gate14 "B07:B07_과일" "C02:C02_어제의_카레"
필요: ffmpeg/ffprobe, Pillow"""
import os, subprocess, sys, glob, shutil, tempfile
from PIL import Image

root = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
rec = os.path.join(root, 'Recordings', 'recipes')
ev = os.path.join(root, 'Docs', 'RecipeQuality', 'evidence')
gate = sys.argv[1]
items = [a.split(':', 1) for a in sys.argv[2:]]
tmp = tempfile.mkdtemp()
for id_, name in items:
    f = os.path.join(rec, name + '.mp4')
    d = float(subprocess.check_output(['ffprobe', '-v', 'error', '-show_entries', 'format=duration', '-of', 'csv=p=0', f]).decode().strip())
    out = os.path.join(tmp, id_)
    os.makedirs(out)
    start = max(0, d - 30)
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-ss', str(start), '-i', f, '-vf', 'fps=2', os.path.join(out, '%03d.png')], check=True)
    best = None
    for p in sorted(glob.glob(os.path.join(out, '*.png'))):
        im = Image.open(p).convert('RGB')
        # 결과 카드: 오른쪽 위 양피지 패널이 화면의 절반 이상을 채운 프레임 중 마지막 것(카드가 다 들어온 뒤)
        pts = [im.getpixel((x, y)) for x in range(1040, 1240, 10) for y in range(40, 280, 10)]
        if sum(1 for r, g, b in pts if r > 220 and g > 200 and b > 160) > len(pts) * .5:
            best = p
    if best:
        shutil.copy(best, os.path.join(ev, f'{id_}_web_result.png'))
    print(id_, '결과 카드 찾음' if best else '결과 카드 못 찾음', f'{d:.1f}s')
ims = [Image.open(os.path.join(ev, f'{i}_web_result.png')) for i, _ in items]
w, h = ims[0].size
cols = 2
rows = (len(ims) + 1) // 2
sheet = Image.new('RGB', (w * cols, h * rows))
for k, im in enumerate(ims):
    sheet.paste(im, ((k % cols) * w, (k // cols) * h))
sheet = sheet.resize((w, h * rows // 2))
sheet.save(os.path.join(ev, f'{gate}_web_results.png'))
shutil.rmtree(tmp, ignore_errors=True)
