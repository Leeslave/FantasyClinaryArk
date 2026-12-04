using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    internal static class HouseBologneseArt
    {
        private static readonly Vector2 Pot = new Vector2(143,96), Side = new Vector2(269,128);
        private static readonly Dictionary<string,PixelSprite> Cache=new Dictionary<string,PixelSprite>();
        private static PixelSprite Shape(string key,int w,int h)
        {
            string id=key+w+":"+h; if(Cache.TryGetValue(id,out var s)) return s;
            var source=ScenarioCookingSprites.Trim("A14House/"+key); s=new PixelSprite(w,h);
            for(int y=0;y<h;y++) for(int x=0;x<w;x++) s.Px[y*w+x]=ScenarioCookingSprites.Sample(source,(x+.5f)/w,(y+.5f)/h);
            Cache[id]=s; return s;
        }
        private static void Sprite(PixelCanvas a,string key,float x,float y,int w,int h,float alpha=1)
        {
            var s=Shape(key,w,h);
            if(alpha>=.999f) { a.Blit(s,Mathf.Round(x-w/2f),Mathf.Round(y-h/2f)); return; }
            for(int j=0;j<h;j++) for(int i=0;i<w;i++) {
                var c=s.Px[j*w+i]; if(c.a>0) a.Blend(Mathf.RoundToInt(x-w/2f)+i,Mathf.RoundToInt(y-h/2f)+j,c,alpha);
            }
        }
        private static Color32 SauceColor(HouseBologneseState s)
            => Mix(Mix(BlArt.SauceC,Hex("#c9512e"),Mathf.Clamp01(s.Liquid/190)*.3f),Hex("#25140f"),s.Burn*.8f);
        private static void Beef(PixelCanvas a,HouseBologneseState s,float cx,float cy,float scale=1)
        {
            if(s.Beef<=0) return;
            // One 150g batch of irregular mince. Repeating the entire mound makes it look like meatballs.
            float coat=s.Tomato>0 ? .35f*Mathf.Clamp01(s.Crush/6) : 0;
            float mixed=s.Tomato>0 ? Mathf.Clamp01(s.Crush/6*.6f+s.SimmerMin/120*.4f) : 0;
            ScenarioNextArt.Piece(a,"A14House/01_beef_raw","A14House/02_beef_browned",Mathf.Clamp01((s.BrownMin+s.SimmerMin*.5f)/6),cx,cy,55*scale,30*scale,1-mixed*.85f,0,SauceColor(s),coat+s.Burn*.35f);
        }
        private static void Sauce(PixelCanvas a,HouseBologneseState s,float cx,float cy,float rx,float ry,float time,float fraction=1)
        {
            if(s.Tomato<=0 || fraction<=0) return;
            float amount=Mathf.Sqrt(Mathf.Clamp01(s.SauceMass/460)*fraction);
            float xr=rx*amount,yr=ry*amount; if(xr<1||yr<1) return;
            var pulp=Shape("06_tomato_crushed",56,40); var mince=Shape("02_beef_browned",56,40); Color32 sauce=SauceColor(s);
            for(int y=Mathf.FloorToInt(cy-yr);y<=cy+yr;y++) for(int x=Mathf.FloorToInt(cx-xr);x<=cx+xr;x++) {
                float e=Sq((x+.5f-cx)/xr)+Sq((y+.5f-cy)/yr);
                if(e>1) continue;
                var texture=ScenarioCookingSprites.Sample(pulp,(x-cx+xr)/(2*xr),(y-cy+yr)/(2*yr));
                Color32 c=texture.a>0 ? Mix(sauce,texture,.25f) : sauce;
                if(s.Beef>0 && Hash(x*3,y*7)>.76f) {
                    var meat=ScenarioCookingSprites.Sample(mince,(x-cx+xr)/(2*xr),(y-cy+yr)/(2*yr));
                    if(meat.a>0) c=Mix(c,meat,.55f);
                }
                a.Blend(x,y,DongpoArt.Shade(c,.7f-(y-cy)/yr*.12f-(e>.86f ? .13f:0),x,y));
            }
        }
        private static void PotFood(PixelCanvas a,HouseBologneseState s,int stage,string action,float t,float time)
        {
            PuddingArt.Burner(a,Pot.x,Pot.y+37,38,11,s.Heat>0,time);
            a.Blit(UdonArt.PotSprite,Pot.x-80,Pot.y-46);
            if(s.Oil>0 && s.Tomato<=0) a.Ellipse(Pot.x,Pot.y,35,11,Rgba(203,148,53,.65f));
            if(s.Wine>0 && s.Tomato<=0) {
                float liquid=Mathf.Sqrt(Mathf.Clamp01((1-Mathf.Clamp01(s.WineMin/4)*.85f)*(action=="wine" && t>=0 ? t : 1)));
                a.Ellipse(Pot.x,Pot.y,48*liquid,15*liquid,Mix(Hex("#782c30"),Hex("#765335"),Mathf.Clamp01(s.WineMin/4)));
            }
            Sauce(a,s,Pot.x,Pot.y,52,19,time);
            if(!(action=="beef" && t>=0)) Beef(a,s,Pot.x,Pot.y,1);
            if(s.Onion>0) for(int i=0;i<18;i++) {
                float x=Pot.x+(Hash(i,32)-.5f)*76,y=Pot.y+(Hash(i,83)-.5f)*22;
                var onion=VegetableSprites.Get("OnionDice");
                float cooked=Mathf.Clamp01(s.SweatMin/5*.6f+s.SimmerMin/120*.4f);
                for(int yy=0;yy<3;yy++) for(int xx=0;xx<4;xx++) {
                    var c=ScenarioCookingSprites.Sample(onion,(xx+.5f)/4,(yy+.5f)/3); if(c.a==0) continue;
                    a.Blend(Mathf.RoundToInt(x)+xx,Mathf.RoundToInt(y)+yy,Mix(c,SauceColor(s),cooked*.85f));
                }
            }
            if(s.Garlic>0) for(int i=0;i<3;i++) Sprite(a,"04_garlic_minced",Pot.x-25+i*23,Pot.y+7,12,7,Mathf.Lerp(1,.35f,Mathf.Clamp01(s.SweatMin/5))*Mathf.Lerp(1,.1f,Mathf.Clamp01(s.SimmerMin/120)));
            if(s.Tomato>0) for(int i=0;i<2;i++)
                ScenarioNextArt.Piece(a,"A14House/05_tomato_whole","A14House/06_tomato_crushed",Mathf.Clamp01(s.Crush/6),Pot.x-18+i*34,Pot.y-6+i*7,29,18,Mathf.Lerp(1,.15f,Mathf.Clamp01(s.SimmerMin/120)),0,SauceColor(s),Mathf.Clamp01(s.SimmerMin/120)*.6f);
            if(s.Heat>0 && s.Tomato>0) {
                GangDoenjangArt.Bubbles(a,Pot.x,Pot.y,43,13,.3f,Mathf.Clamp01(1-s.Liquid/180),SauceColor(s),time);
                JokbalTacoArt.Steam(a,Pot.x-12,Pot.y-25,43,.35f,time);
            }
            KimchiJeonArt.Knob(a,34,148,(int)s.Heat);
            if(stage==5) {
                // Fixed water reference, not a progress bar painted into an ingredient.
                a.FillRect(219,103,2,27,Hex("#392820")); a.FillRect(219,118,7,1,Hex("#e7c982"));
                float wet=Mathf.Clamp01(s.Liquid/180); a.FillRect(220,129-wet*25,4,wet*25,wet<.15f ? Hex("#c95740") : Hex("#ba663d"));
            }
        }
        internal static void Scene(PixelCanvas a,HouseBologneseState s,int stage,string action,float t,float time)
        {
            if(stage==0) { GarlicBoard(a,s,action,t); return; }
            if(stage==6) { PastaPot(a,s,action,time); return; }
            if(stage>=7) { PastaPan(a,s,stage,action,t,time); return; }
            PotFood(a,s,stage,action,t,time);
            if(stage==1) {
                if(s.Oil<=0) Sprite(a,"08_olive_oil",269,100,26,37);
                if(s.Beef<=0) { FinalArt.Plate(a,269,139,30,13); Sprite(a,"01_beef_raw",269,131,55,30); }
            }
            if(stage==2 && s.Wine<=0) Sprite(a,"07_wine_pitcher",269,115,38,37);
            if(stage==3) {
                if(s.Garlic<=0) { FinalArt.Plate(a,268,107,24,11); Sprite(a,"04_garlic_minced",268,104,34,19); }
                if(s.Onion<=0) { FinalArt.Plate(a,268,143,24,11); VegetableSprites.Draw(a,"OnionDicePile",268,140,.7f); }
            }
            if(stage==4 && s.Tomato<=0) {
                FinalArt.Plate(a,267,127,29,13); Sprite(a,"05_tomato_whole",258,119,30,20); Sprite(a,"05_tomato_whole",277,128,30,20);
            }
        }
        private static void GarlicBoard(PixelCanvas a,HouseBologneseState s,string action,float t)
        {
            if(action=="wash") {
                BnArt.Sink(a,112,112,156,64); BnArt.Faucet(a,106,96,134,t>=0,0);
                for(int i=0;i<3;i++) Sprite(a,"03_garlic_clove",85+i*23,115,18,15); return;
            }
            a.Blit(KitchenArt.CuttingBoard(198,78),13,64); FinalArt.Plate(a,173,126,26,13);
            int chopped=Mathf.RoundToInt(s.GarlicChop); if(action=="chop" && t>=0 && t<.5f) chopped--;
            chopped=Mathf.Clamp(chopped,0,6);
            for(int i=0;i<3;i++) {
                float done=Mathf.Clamp01((chopped-i*2)/2f);
                if(done<1) {
                    if(s.GarlicSlices>i) GarlicSlivers(a,58+i*28,104,s.GarlicTurn>=1,done);
                    else Sprite(a,"03_garlic_clove",58+i*28,104,21,17,1-done);
                }
            }
            if(chopped>0) Sprite(a,"04_garlic_minced",s.GarlicCollected>0 ? 173 : 112,s.GarlicCollected>0 ? 122 : 131,12+chopped*4,8+chopped*2);
            if(s.GarlicTrim>0) for(int i=0;i<s.GarlicTrim;i++) a.FillRect(24+i*4,82,3,2,Hex("#91633e"));
        }
        private static void GarlicSlivers(PixelCanvas a,float cx,float cy,bool turned,float chopped)
        {
            var clove=Shape("03_garlic_clove",21,17);
            for(int strip=0;strip<5;strip++) for(int y=0;y<17;y++) for(int x=0;x<3;x++) {
                if(chopped>0 && strip<2) continue;
                int sx=strip*4+x; if(sx>=21) continue;
                var c=clove.Px[y*21+sx]; if(c.a==0) continue;
                int xx=strip*5+x-12,yy=y-8;
                a.Blend(Mathf.RoundToInt(cx)+(turned ? yy : xx),Mathf.RoundToInt(cy)+(turned ? -xx : yy),c);
            }
        }
        private static void PastaPot(PixelCanvas a,HouseBologneseState s,string action,float time)
        {
            PuddingArt.Burner(a,Pot.x,Pot.y+37,38,11,s.BoilHeat>0,time); a.Blit(UdonArt.PotSprite,Pot.x-80,Pot.y-46);
            KimchiJeonArt.Knob(a,34,148,(int)s.BoilHeat);
            if(s.BoilWater>0) {
                float level=Mathf.Clamp01(s.BoilWater/1000);
                a.Ellipse(Pot.x,Pot.y+10*(1-level),40+12*level,14+5*level,Mix(Hex("#627d85"),Hex("#c9c1a0"),Mathf.Clamp01(s.BoilMin/8)*.4f));
            }
            if(s.Pasta>0 && s.Drained<1) {
                float soft=Mathf.Clamp01(s.BoilMin/8);
                NpArt.Tangle(a,Pot.x,Pot.y,46,15,Mix(Hex("#c3a45b"),NpArt.CookedC,soft),28,2,.4f);
            }
            if(s.BringBoil>=5) { GangDoenjangArt.Bubbles(a,Pot.x,Pot.y,45,14,.6f,0,Hex("#a8b5b1"),time); JokbalTacoArt.Steam(a,Pot.x-10,Pot.y-25,44,.5f,time); }
            if(s.Pasta<=0) NpArt.Bundle(a,269,113);
            if(s.Drained>0) MashArt.Colander(a,41,120,24,9,12,c=>NpArt.Tangle(c,41,119,19,6,NpArt.CookedC,24,2,.3f));
            a.Blit(EggplantArt.Cup(Mathf.Clamp01(s.Reserve/50),true),257,138);
        }
        private static void PastaPan(PixelCanvas a,HouseBologneseState s,int stage,string action,float t,float time)
        {
            const float cx=143,cy=99;
            if(stage==8) {
                Served(a,s,91,100,time,s.Plated);
                // The remaining pan contents decrease by the same fraction that reaches the plate.
                if(s.Plated<1) DrawPan(a,s,270,115,30,12,time,1-s.Plated);
                return;
            }
            PuddingArt.Burner(a,cx,cy+17,38,11,s.Heat>0,time); DrawPan(a,s,cx,cy,62,24,time,1);
            var small=UdonArt.PotSprite;
            a.BlitScaled(small,237,114,65,small.H*65f/small.W);
            if(s.SaucePan<=0) Sauce(a,s,269,132,21,8,time);
            MashArt.Colander(a,41,120,24,9,12,c=> { if(s.PastaPan<=0&&s.Pasta>0&&s.Drained>0) NpArt.Tangle(c,41,119,19,6,NpArt.CookedC,24,2,.3f); });
            a.Blit(EggplantArt.Cup(Mathf.Clamp01((s.Reserve-s.PastaWater-s.ExtraWater)/50),true),205,139);
            KimchiJeonArt.Knob(a,182,148,(int)s.Heat);
        }
        private static void DrawPan(PixelCanvas a,HouseBologneseState s,float cx,float cy,float rx,float ry,float time,float fraction)
        {
            EggplantArt.Pan(a,cx,cy,rx,ry);
            Sauce(a,s,cx,cy,rx*.78f,ry*.7f,time,s.SaucePan*fraction);
            if(s.PastaPan>0 && fraction>0) {
                float coat=Mathf.Clamp01(s.Mix/6)*Mathf.Clamp01(s.SaucePan);
                Color32 col=Mix(NpArt.CookedC,SauceColor(s),coat*.6f);
                NpArt.Tangle(a,cx,cy,rx*.65f,ry*.65f,col,Mathf.RoundToInt(32*fraction),2+Mathf.RoundToInt(s.Mix),.5f,3);
            }
            if(s.PastaWater+s.ExtraWater>0 && s.Mix<6) a.Ellipse(cx+12,cy+4,18,5,Rgba(210,194,155,.45f*(1-s.Mix/6)));
        }
        internal static void Served(PixelCanvas a,HouseBologneseState s,float cx,float cy,float time,float portion=1)
        {
            EggplantArt.Plate(a,cx,cy,62,23);
            float actual=portion*Mathf.Clamp01(s.PastaPan/100); if(actual<=0) return;
            float r=Mathf.Sqrt(actual); Color32 col=Mix(NpArt.CookedC,SauceColor(s),Mathf.Clamp01(s.SaucePan)*Mathf.Clamp01(s.Mix/6)*.6f);
            Sauce(a,s,cx,cy+2,44,15,time,s.SaucePan*portion);
            NpArt.Tangle(a,cx,cy,35*r,12*r,col,Mathf.RoundToInt(28*actual),6,.5f,2);
            NpArt.Nest(a,cx,cy,27*r,10*r,14*r,col);
            if(s.SaucePan>0 && s.Beef>0) for(int i=0;i<22*actual;i++)
                ScenarioNextArt.Piece(a,"A14House/01_beef_raw","A14House/02_beef_browned",Mathf.Clamp01((s.BrownMin+s.SimmerMin*.5f)/6),cx+(Hash(i,87)-.5f)*57*r,cy-4+(Hash(i,36)-.5f)*17*r,5,4,1,0,SauceColor(s),.2f);
            // A few exposed curved strands remain legible between the meat sauce, without adding toppings.
            NpArt.Tangle(a,cx,cy-4,37*r,11*r,Mix(NpArt.CookedC,SauceColor(s),Mathf.Clamp01(s.SaucePan)*.55f),10,12,.6f,9*r);
        }
        internal static void Tools(PixelCanvas a,HouseBologneseState s,int stage,string action,float t,float time)
        {
            if(action=="done") return;
            if(stage==0) {
                if(action=="wash") return;
                if(action=="turn"||action=="collect") { FinalArt.Knife(a,195,90); VegetablePrepArt.Claw(a,98,81); return; }
                float x=action=="chop" ? 58+Mathf.Clamp(Mathf.Floor(s.GarlicChop/2),0,2)*28 : 63;
                FinalArt.Knife(a,x,96+(t>=0 ? Mathf.Sin(t*Mathf.PI)*12 : 0)); VegetablePrepArt.Claw(a,x+19,79); return;
            }
            if(t<0) return;
            if(action=="beef") {
                var p=Vector2.Lerp(Side,Pot,t); p.y-=Mathf.Sin(t*Mathf.PI)*22;
                Sprite(a,"01_beef_raw",p.x,p.y,55,30);
            }
            else if(action=="oil"||action=="wine"||action=="pastaWater"||action=="extraWater"||action.StartsWith("water"))
            {
                Vector2 p=Vector2.Lerp(new Vector2(269,115),new Vector2(Pot.x+39,Pot.y-26),Mathf.Clamp01(t*2));
                if(action=="wine") Sprite(a,"07_wine_pitcher",p.x,p.y,38,37);
                else if(action=="oil") ScenarioNextArt.Piece(a,"A14House/08_olive_oil",null,0,p.x,p.y,26,37,1,-.7f);
                else a.Blit(EggplantArt.Cup(1-t,true),p.x-11,p.y-13);
                VegetablePrepArt.Claw(a,p.x+8,p.y-26);
                if(t>.3f && t<.95f) {
                    Color32 c=action=="wine" ? Hex("#752b38") : action=="oil" ? Hex("#d9ae4b") : Hex("#d4d1b4");
                    for(int i=0;i<16;i++) {float f=i/15f; a.FillRect(Mathf.Lerp(p.x-17,Pot.x+16,f),Mathf.Lerp(p.y-12,Pot.y+2,f),2,2,c);}
                }
            }
            else if(action=="mix"||action=="scrape"||action=="break"||action=="crush"||action.Contains("stir")||action=="sweatStir")
                GangDoenjangArt.WoodSpoon(a,Pot.x+Mathf.Sin(t*Mathf.PI*2)*25,Pot.y+Mathf.Cos(t*Mathf.PI*2)*8);
            else if(action=="plate") BlArt.Tongs(a,210,64,113,95+Mathf.Sin(t*Mathf.PI)*6,.4f);
        }
    }
}
