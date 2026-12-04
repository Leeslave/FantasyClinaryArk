from pathlib import Path
from PIL import Image,ImageDraw
import uuid,shutil,json
root=Path('ArtTest/A14HouseBolognese_2026-11-30');dest=Path('Assets/RecipeLab/Resources/ScenarioStages/A14House');dest.mkdir(exist_ok=True)
im=Image.open(root/'ingredients_raw.png').convert('RGBA');assert im.size==(1536,768),im.size
names=['01_beef_raw','02_beef_browned','03_garlic_clove','04_garlic_minced','05_tomato_whole','06_tomato_crushed','07_wine_pitcher','08_olive_oil']
review=Image.new('RGBA',(4*192,2*216),(44,32,29,255));d=ImageDraw.Draw(review)
for i,name in enumerate(names):
 cell=im.crop((i%4*384,i//4*384,(i%4+1)*384,(i//4+1)*384));a=cell.getchannel('A');a=a.point(lambda v:255 if v>=128 else 0);cell.putalpha(a);box=a.getbbox();assert box
 cell=cell.crop(box);cell.thumbnail((56,56),Image.Resampling.NEAREST);sprite=Image.new('RGBA',(64,64));sprite.paste(cell,((64-cell.width)//2,(64-cell.height)//2))
 sprite.save(dest/(name+'.png'));(dest/(name+'.png.meta')).write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
 review.paste(sprite.resize((192,192),Image.Resampling.NEAREST),(i%4*192,i//4*216),sprite.resize((192,192),Image.Resampling.NEAREST));d.text((i%4*192+3,i//4*216+194),name,fill='white')
review.convert('RGB').save(root/'ingredients_review.png')
(dest.parent/'A14House.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\nfolderAsset: yes\n',encoding='utf-8')
print('extracted',len(names),'sprites; binary alpha; nearest-neighbor only')
