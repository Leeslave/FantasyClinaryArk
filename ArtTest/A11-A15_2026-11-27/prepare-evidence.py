from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import shutil
HERE=Path(__file__).resolve().parent
source=HERE.parents[1]/'tmp/ScenarioStageQA/Logs/ScenarioThirdStageQA'
dest=HERE/'InGame';dest.mkdir(exist_ok=True)
for f in source.iterdir():
    if f.suffix in ['.png','.txt']:shutil.copy2(f,dest/f.name)
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',21)
choices=[('A11','마파두부',6),('A12','미역국',3),('A13','보쌈',8),('A14','볼로네제 파스타',6),('A15','비빔국수',5)]
out=Image.new('RGB',(1280,1950),'#30221f');d=ImageDraw.Draw(out)
for row,(rid,name,step) in enumerate(choices):
    y=row*390;d.text((8,y+2),rid+' '+name+' · 이전 / Scenario 적용',font=font,fill='#ffe7bb')
    for col,tag in enumerate(['before','end']):out.paste(Image.open(dest/f'{rid}_step{step:02}_{tag}.png').resize((640,360),Image.Resampling.NEAREST),(col*640,y+30))
out.save(HERE/'before-after.png')
for kind in ['mid','end']:
    files=sorted(dest.glob('*_'+kind+'.png'));sheet=Image.new('RGB',(1600,((len(files)+4)//5)*202),'#30221f');d=ImageDraw.Draw(sheet)
    for i,f in enumerate(files):
        x=i%5*320;y=i//5*202;sheet.paste(Image.open(f).resize((320,180),Image.Resampling.NEAREST),(x,y));d.text((x+4,y+182),f.stem,fill='white')
    sheet.save(HERE/('ui-'+kind+'.png'))
for tag in ['result','noinput_result']:
    sheet=Image.new('RGB',(1280,1170),'#30221f');d=ImageDraw.Draw(sheet)
    for i,(rid,name,step) in enumerate(choices):
        x=i%2*640;y=i//2*390;d.text((x+8,y+2),rid+' '+name,font=font,fill='#ffe7bb');sheet.paste(Image.open(dest/f'{rid}_{tag}.png').resize((640,360),Image.Resampling.NEAREST),(x,y+30))
    sheet.save(HERE/(tag+'s.png'))
