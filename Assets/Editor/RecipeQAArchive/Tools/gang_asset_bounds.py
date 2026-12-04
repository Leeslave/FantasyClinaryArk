from PIL import Image
for f in ['A03/04_chili_rings','A03/07_tofu']:
 im=Image.open('Assets/RecipeLab/Resources/ScenarioStages/'+f+'.png')
 pts={(x,y) for y in range(im.height) for x in range(im.width) if im.getpixel((x,y))[3]}; cs=[]
 while pts:
  q=[pts.pop()]; c=[]
  while q:
   p=q.pop(); c.append(p)
   for dx,dy in [(1,0),(-1,0),(0,1),(0,-1)]:
    z=(p[0]+dx,p[1]+dy)
    if z in pts: pts.remove(z); q.append(z)
  cs.append((len(c),(min(x for x,y in c),min(y for x,y in c),max(x for x,y in c)+1,max(y for x,y in c)+1)))
 print(f,sorted(cs,reverse=True)[:4])
