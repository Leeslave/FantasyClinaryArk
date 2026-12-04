"""Extract fixed atlas cells. Never paints or invents food; preserves generated originals."""
from pathlib import Path
import hashlib
import json
from PIL import Image, ImageDraw, ImageFont

HERE = Path(__file__).resolve().parent
spec = json.loads((HERE/'scenario-request.json').read_text(encoding='utf-8'))['manifest']
font = ImageFont.truetype('C:/Windows/Fonts/malgun.ttf', 19)
small = ImageFont.truetype('C:/Windows/Fonts/malgun.ttf', 13)
report = {'method':'Find clear row/column gutters near requested cell boundaries; crop actual object bounds; uniform nearest-neighbor fitting into64x64 with4px padding. Alpha threshold128 ->0/255; transparent RGB zero. No palette quantization, repainting, sharpening, interpolation or paid postprocessing.', 'recipes':{}}

def cuts(im, axis):
    mask=im.getchannel('A').point(lambda a:255 if a>=128 else 0)
    # At least one clear line is required. A failed grid must be reviewed, never silently clipped.
    result=[0]
    for target in range(384, mask.size[axis], 384):
        candidates=[]
        for pos in range(max(1,target-150),min(mask.size[axis]-1,target+150)):
            line=mask.crop((pos,0,pos+1,mask.height)) if axis==0 else mask.crop((0,pos,mask.width,pos+1))
            if line.getbbox() is None:
                candidates.append(pos)
        if not candidates:
            raise ValueError(f'No clear gutter near {target} on axis{axis}')
        result.append(min(candidates,key=lambda p:abs(p-target)))
    return result+[mask.size[axis]]
overview = Image.new('RGB',(1500,1000),'#30221f')
for di,(rid,r) in enumerate(spec['recipes'].items()):
    path = HERE/f'{rid}_raw.png'
    if not path.exists():
        continue
    im=Image.open(path).convert('RGBA')
    if im.size!=(1536,768):
        raise ValueError(f'{rid}: actual size {im.size}; expected1536x768')
    dest=HERE/rid
    dest.mkdir(exist_ok=True)
    board=Image.new('RGB',(1024,660),'#30221f')
    draw=ImageDraw.Draw(board)
    draw.text((16,8),f'{rid} {r["name"]} · Scenario 생성 아트 검토',font=font,fill='#ffe7bb')
    cells=[]
    ys=cuts(im,1)
    xs=[]
    for row in range(2):
        xs.append(cuts(im.crop((0,ys[row],im.width,ys[row+1])),0))
    prepared=[]
    for i,cell in enumerate(r['cells']):
        row,col=i//4,i%4
        box=(xs[row][col],ys[row],xs[row][col+1],ys[row+1])
        crop=im.crop(box)
        mask=crop.getchannel('A').point(lambda a:255 if a>=128 else 0)
        bbox=mask.getbbox()
        if not bbox:
            raise ValueError(f'Empty cell {rid}:{i+1}')
        prepared.append((box,crop.crop(bbox),bbox))
    vessel_indices=[i for i,c in enumerate(r['cells']) if c['name'].startswith(('pan_','wok_','pot_'))]
    vessel_scale=min([1/6]+[56/max(prepared[i][1].size) for i in vessel_indices])
    for i,cell in enumerate(r['cells']):
        source_box,crop,source_bbox=prepared[i]
        raw_alpha=crop.getchannel('A')
        soft=sum(1 for a in raw_alpha.getdata() if 0<a<255)
        scale=vessel_scale if i in vessel_indices else min(1/6,56/max(crop.size))
        reduced=crop.resize((max(1,round(crop.width*scale)),max(1,round(crop.height*scale))),Image.Resampling.NEAREST)
        sprite=Image.new('RGBA',(64,64))
        sprite.paste(reduced,((64-reduced.width)//2,(64-reduced.height)//2))
        pixels=[(rr,gg,bb,255) if aa>=128 else (0,0,0,0) for rr,gg,bb,aa in sprite.getdata()]
        sprite.putdata(pixels)
        bbox=sprite.getbbox()
        name=f'{i+1:02}_{cell["name"]}.png'
        sprite.save(dest/name)
        bx,by=(i%4)*256,(i//4)*300+42
        # Show exactly64px, and the same64px enlarged3x; labels stay outside asset files.
        board.paste(sprite.resize((192,192),Image.Resampling.NEAREST),(bx+32,by),sprite.resize((192,192),Image.Resampling.NEAREST))
        board.paste(sprite,(bx+184,by+204),sprite)
        draw.text((bx+8,by+276),f'{i+1:02} {cell["name"]}',font=small,fill='#eadac3')
        cells.append({'file':str((dest/name).relative_to(HERE)), 'size':[64,64], 'source_box':source_box,'source_bbox':source_bbox,'scale':scale,'alpha_values':sorted(set(sprite.getchannel('A').getdata())), 'bbox':bbox,'source_soft_alpha_pixels':soft,'edge_contact':bool(bbox and (bbox[0]==0 or bbox[1]==0 or bbox[2]==64 or bbox[3]==64)), 'sha256':hashlib.sha256((dest/name).read_bytes()).hexdigest()})
    board.save(HERE/f'{rid}_review.png')
    # Overview contains the first3 preparation states, three cooking states, and serving state.
    ox,oy=(di%3)*500,(di//3)*500
    od=ImageDraw.Draw(overview)
    od.text((ox+12,oy+8),f'{rid} {r["name"]}',font=font,fill='#ffe7bb')
    for j,index in enumerate([0,1,2,3,4,5,6,7]):
        sprite=Image.open(dest/f'{index+1:02}_{r["cells"][index]["name"]}.png').convert('RGBA')
        enlarged=sprite.resize((128,128),Image.Resampling.NEAREST)
        overview.paste(enlarged,(ox+(j%3)*160,oy+40+(j//3)*144),enlarged)
    report['recipes'][rid]={'raw_size':list(im.size),'raw_sha256':hashlib.sha256(path.read_bytes()).hexdigest(),'source_alpha_values_count':len(set(im.getchannel('A').getdata())),'cells':cells}
overview.crop((0,0,1500,1000)).save(HERE/'A11-A15_overview.png')
(HERE/'validation.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({rid:{'cells':len(r['cells']),'edge_contact':[c['file'] for c in r['cells'] if c['edge_contact']]} for rid,r in report['recipes'].items()},ensure_ascii=False))
