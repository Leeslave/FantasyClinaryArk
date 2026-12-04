using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    internal static class StewArt
    {
        private static PixelSprite board;
        private static readonly Color32 Potato = Hex("#efd394"), Carrot = Hex("#f69739"), Onion = Hex("#f4e6bb");
        private static readonly Vector2[] Wedge = { new Vector2(-1,-.4f),new Vector2(-.3f,-1),new Vector2(.65f,-.7f),new Vector2(1,.3f),new Vector2(.3f,.8f),new Vector2(-.75f,.6f) };
        private static readonly Vector2[] PotatoAt = {new Vector2(-29,-6),new Vector2(-5,-8),new Vector2(22,-5),new Vector2(-19,12),new Vector2(16,12)};
        private static readonly Vector2[] CarrotAt = {new Vector2(-38,4),new Vector2(8,-13),new Vector2(36,5),new Vector2(-2,13),new Vector2(-20,-15)};
        public static Color32 CurryColor(StewState s) => Mix(Hex("#c4923e"),Hex("#69401e"),Mathf.Clamp01(s["dissolve"] / 5f) * .7f);

        // Six-sided potato wedges: a broad starchy face, facets and softened corners after simmering.
        private static void WedgePiece(PixelCanvas a,float cx,float cy,float r,Color32 col,float cook,int seed)
        {
            float rr = r * (cook > 1.3f ? .8f : 1);
            for(int y=Mathf.FloorToInt(cy-rr);y<=cy+rr;y++)
            for(int x=Mathf.FloorToInt(cx-rr-1);x<=cx+rr+1;x++)
            {
                float u=(x-cx)/rr,v=(y-cy)/(rr*.75f);
                bool inside=false;
                for(int i=0,j=Wedge.Length-1;i<Wedge.Length;j=i++)
                { Vector2 p=Wedge[i],q=Wedge[j]; if((p.y>v)!=(q.y>v)&&u<(q.x-p.x)*(v-p.y)/(q.y-p.y)+p.x) inside=!inside; }
                if(!inside) continue;
                float facet=v<-.1f-u*.35f?.95f:u>.15f?.58f:.78f;
                if(cook<.15f && u<-.5f) facet-=.12f;
                if(cook>1.3f && Hash(x+seed,y)>.83f) continue;
                a.Blend(x,y,DongpoArt.Shade(col,facet+(Hash(x/2,y/2+seed)-.5f)*.1f,x,y));
            }
        }

        // Half moons show a flat cut edge and the curved skin; curry carrots instead have angular cuts.
        private static void CarrotPiece(PixelCanvas a,float cx,float cy,float r,bool moon,float cook)
        {
            if(!moon) { WedgePiece(a,cx,cy,r,Mix(Carrot,Hex("#c47b31"),Mathf.Clamp01(cook)*.3f),cook,17); return; }
            for(int y=Mathf.FloorToInt(cy-r*.65f);y<=cy+r*.65f;y++)
            for(int x=Mathf.FloorToInt(cx-r);x<=cx+r;x++)
            {
                float u=(x-cx)/r,v=(y-cy)/(r*.7f);
                if(u*u+v*v>1 || u<-.08f) continue;
                float light=.9f-u*.22f-v*.14f;
                if(u*u+v*v>.7f) light-=.22f;
                a.Blend(x,y,DongpoArt.Shade(Carrot,light,x,y));
            }
        }

        private static void OnionSlice(PixelCanvas a,float x,float y,float r,float cooked)
        {
            Color32 c=Mix(Onion,Hex("#cda26b"),Mathf.Clamp01(cooked)*.6f);
            for(int band=0;band<3;band++)
            for(float t=-1.1f;t<1.05f;t+=.07f)
            {
                float rr=r-band*2;
                float px=x+Mathf.Cos(t)*rr,py=y+Mathf.Sin(t)*rr*.58f;
                a.FillRect(Mathf.Round(px),Mathf.Round(py),2,2,DongpoArt.Shade(c,.95f-band*.12f,(int)px,(int)py));
            }
        }

        // Thin beef is a folded ribbon with pale fat seams, never a cube.
        private static void Beef(PixelCanvas a,float x,float y,float k,float cooked,bool pork=false)
        {
            if(pork)
            {
                WedgePiece(a,x,y,8*k,Mix(Hex("#d88179"),Hex("#b38a67"),Mathf.Clamp01(cooked)),.5f,7);
                a.FillRect(x-4*k,y-3*k,7*k,2*k,Hex("#f0d4bb")); return;
            }
            Color32 col=Mix(Hex("#ce6c68"),Hex("#9e7553"),Mathf.Clamp01(cooked));
            for(int j=0;j<6*k;j++)
            for(int i=0;i<24*k;i++)
            {
                float xx=x-12*k+i, yy=y+j+Mathf.Sin(i/(4*k))*2*k;
                float l=j<2*k?.95f:.58f;
                a.Blend((int)xx,(int)yy,DongpoArt.Shade(col,l,(int)xx,(int)yy));
                if(j==Mathf.RoundToInt(2*k)&&i%9<6) a.Blend((int)xx,(int)yy,Hex("#e2c2a1"));
            }
        }

        private static void Tendon(PixelCanvas a,float x,float y,float k,float cooked)
        {
            Color32 c=Mix(Hex("#b78378"),Hex("#d7bd91"),Mathf.Clamp01(cooked));
            for(int i=0;i<4;i++)
            {
                float xx=x+(i-1.5f)*5*k,yy=y+Mathf.Sin(i*2.3f)*3*k;
                WedgePiece(a,xx,yy,5*k,c,cooked,31+i);
                a.FillRect(xx-2*k,yy-k,4*k,k,Hex("#f4e4c8"));
            }
        }

        private static void Radish(PixelCanvas a,float x,float y,float r,float cooked,float bevel)
        {
            Color32 c=Mix(Hex("#eeeeda"),Hex("#d9bd7a"),Mathf.Clamp01(cooked)*.65f);
            a.Ellipse(x+1,y+5,r,r*.55f,KitchenArt.Out);
            for(int j=4;j>=0;j--) a.Ellipse(x,y+j,r-1,r*.52f,DongpoArt.Shade(c,.65f-j*.025f,(int)x,(int)y+j));
            a.Ellipse(x,y,r-1,r*.52f,DongpoArt.Shade(c,.98f,(int)x,(int)y));
            if(bevel>0) a.Ellipse(x,y+1,r-3,r*.38f,DongpoArt.Shade(c,.84f,(int)x,(int)y));
            for(int i=0;i<5;i++)
            {
                float ang=i*Mathf.PI*2/5;
                a.FillRect(x+Mathf.Cos(ang)*r*.5f,y+Mathf.Sin(ang)*r*.23f,1,1,Mix(c,Hex("#bfb38a"),.5f));
            }
        }

        private static void Egg(PixelCanvas a,float x,float y,float k,float peel,float simmer)
        {
            Color32 c=peel<1?Hex("#c49a75"):Mix(Hex("#fff5d9"),Hex("#cda873"),Mathf.Clamp01(simmer/10)*.35f);
            for(int j=Mathf.FloorToInt(-10*k);j<=10*k;j++)
            for(int i=Mathf.FloorToInt(-8*k);i<=8*k;i++)
            {
                float u=i/k,v=j/k,r=7.5f*(1+v*.014f);
                float e=u*u/(r*r)+v*v/100f;
                if(e>1)continue;
                int xx=Mathf.RoundToInt(x)+i,yy=Mathf.RoundToInt(y)+j;
                Color32 cc=DongpoArt.Shade(c,.91f-u*.025f-v*.01f,xx,yy);
                a.Blend(xx,yy,cc);
            }
        }

        private static void Ingredients(PixelCanvas a,StewState s,float x,float y,float k,bool served=false)
        {
            float portion=served?(s.Dish=="C23"?Mathf.Clamp01(s["plate"]/3):s.Curry?Mathf.Clamp01(s["ladle"]/2):1):1;
            if(s.Dish=="C05")
            {
                if(s["radishpot"]>0 || served && s["plate"]>0)
                { Radish(a,x-21*k,y+2*k,14*k,s["stew"]/30,s["bevel"]); Radish(a,x-7*k,y-9*k,12*k,s["stew"]/30,s["bevel"]); }
                if(s["tendonpot"]>0 || served && s["plate"]>0) { Tendon(a,x+30*k,y-12*k,k*1.1f,s["tender"]/75); Tendon(a,x+32*k,y+10*k,k,s["tender"]/75); }
                if(s["eggin"]>0) Egg(a,x+8*k,y+5*k,k*1.15f,s["eggpeel"],s["eggstew"]);
                if(!served&&s["eggin"]>1)Egg(a,x+3*k,y-14*k,k*.75f,s["eggpeel"],s["eggstew"]);
                return;
            }
            float cook=s["simmer"]>0?s["simmer"]/17:s["stew"]/17;
            Color32 pc=Mix(Potato,Hex("#b58742"),Mathf.Clamp01(s["soy"]/2)*.35f+Mathf.Clamp01(s["dissolve"]/5)*.22f);
            for(int i=0;i<Mathf.CeilToInt(5*portion);i++)
            {
                float xx=x+PotatoAt[i].x*k,yy=y+PotatoAt[i].y*k;
                if(s["potatoin"]>0) WedgePiece(a,xx,yy,(s.Dish=="C23"?12:9)*k,pc,cook,i);
            }
            for(int i=0;i<Mathf.CeilToInt(5*portion);i++)
            {
                float xx=x+CarrotAt[i].x*k,yy=y+CarrotAt[i].y*k;
                if(s["carrotin"]>0) CarrotPiece(a,xx,yy,6*k,s.Dish=="C23",cook);
                if(s["onionin"]>0) OnionSlice(a,x-26*k+i*10*k,y-7*k+(i%2)*11*k,7*k,cook);
            }
            if(s["meatin"]>0)
                for(int i=0;i<Mathf.CeilToInt(3*portion);i++) Beef(a,x-24*k+i*23*k,y+3*k+(i%2)*-15*k,(s.Dish=="C23"?1:.7f)*k,s["beeffry"],s.Dish=="C02");
            if(s["konnyaku"]>0)
                for(int i=0;i<6;i++) for(float t=0;t<18;t+=.5f)
                    a.FillRect(x+15*k+Mathf.Sin(t*.3f+i)*12*k,y-5*k+t*.5f,1,1,Hex("#dad1b0"));
        }

        private static void Pot(PixelCanvas a,StewState s,float time,float x=126,float y=110,float scale=1,bool flame=true,float portion=1)
        {
            float water=s.Dish=="C05"?s["dashiwater"]/4:s["water"]/(s.Dish=="C23"?2:3);
            bool curry=s.Curry&&s["dissolve"]>0;
            float stew=s["stew"];
            Color32 broth=curry?CurryColor(s):s.Dish=="C05"?Mix(Hex("#e5d6a2"),Hex("#c29b58"),Mathf.Clamp01(s["soy"]/2)*.55f):Hex("#c59b55");
            if(s["fire"]>2.5f&&s.Dish=="C05")broth=Hex("#a99a7c");
            float level=Mathf.Clamp01(water)*(s.Dish=="C23"?Mathf.Max(.25f,1-stew*.025f):.88f)*portion;
            if(s.Curry&&s["divide"]>0&&s["return"]==0)level*=.15f;
            if(s["return"]>0)level*=.7f;
            if(flame) PuddingArt.Burner(a,x,y+26*scale,45*scale,15*scale,true,time);
            PuddingArt.Saucepan(a,x,y,54*scale,21*scale,17*scale,broth,level,
                flame&&water>0?(s.Dish=="C05"?.15f:.35f):0,time);
            float remaining=s.Curry&&s["divide"]>0&&s["return"]==0?.2f:portion;
            Ingredients(a,s,x,y+(1-level)*7,scale*.85f*Mathf.Max(.2f,remaining));
            if(curry&&s["roux"]>0&&s["dissolve"]<4)
                for(int i=0;i<Mathf.Min(4,s["roux"]);i++)
                { a.FillRect(x-18+i*17,y-4,12,7,Hex("#654028")); a.FillRect(x-18+i*17,y-4,11,2,Hex("#8f6038")); }
            if(flame&&water>0)JokbalTacoArt.Steam(a,x,y-10,55*scale,.45f,time);
        }

        private static void Board(PixelCanvas a) => a.Blit(board??=KitchenArt.CuttingBoard(284,82),18,77);

        private static void Prep(PixelCanvas a,StewState s,string key,float time,float anim)
        {
            Board(a);
            // Uncut stock becomes smaller as genuinely different cut shapes accumulate.
            float p=Mathf.Clamp01(s["cutpotato"]/4),o=Mathf.Clamp01(s["cutonion"]/4),c=Mathf.Clamp01(s["cutcarrot"]/(s.Dish=="C23"?6:4));
            if(p<1) { a.Ellipse(54,113,18*(1-p*.6f),12,Hex("#ac854a")); a.Ellipse(51,110,15*(1-p*.6f),10,Potato); }
            for(int i=0;i<Mathf.Min(9,s["cutpotato"]);i++)WedgePiece(a,43+(i%3)*14,137+(i/3)*-12,8,Potato,0,i);
            if(o<1) { a.Ellipse(132,110,17*(1-o*.6f),14,Hex("#ba894b")); a.Ellipse(131,108,14*(1-o*.6f),12,Onion); }
            for(int i=0;i<Mathf.Min(9,s["cutonion"]);i++)OnionSlice(a,119+i*4,139+(i%2)*-7,10,0);
            if(c<1)
            {
                for(int i=0;i<38*(1-c*.7f);i++)a.FillRect(199+i,108+i*.1f,1,Mathf.Max(2,12-i*.2f),Carrot);
                a.FillRect(194,107,5,13,Hex("#ca672c"));
            }
            for(int i=0;i<Mathf.Min(10,s["cutcarrot"]);i++)CarrotPiece(a,204+(i%3)*11,137-(i/3)*9,7,s.Dish=="C23",0);
            if(s.Dish=="C02")
            {
                if(s["cutmeat"]<4)Beef(a,271,110,1.5f,0,true);
                for(int i=0;i<Mathf.Min(8,s["cutmeat"]);i++)Beef(a,263+(i%2)*14,132-(i/2)*10,.8f,0,true);
            }
            else Beef(a,266,122,1.4f,0);
        }

        private static void Container(PixelCanvas a,StewState s,float x,float y,float amount,bool lid)
        {
            a.FillRect(x-34,y-7,68,26,KitchenArt.Out);
            a.FillRect(x-33,y-6,66,24,Hex("#a8c6c1"));
            a.FillRect(x-30,y-4,60,12,Hex("#e4f1df"));
            if(amount>0)
            {
                a.FillRect(x-28,y-2,56,9+Mathf.Min(6,amount*4),CurryColor(s));
                WedgePiece(a,x-12,y+1,6,Potato,s["simmer"]/17,1);CarrotPiece(a,x+12,y+3,4,false,1);
            }
            if(lid) { a.FillRect(x-35,y-9,70,4,Hex("#c6ded9"));a.FillRect(x-32,y-8,64,1,Hex("#f8fffa")); }
        }

        private static void Cold(PixelCanvas a,StewState s,float time)
        {
            Pot(a,s,time,62,111,.66f,false);
            Container(a,s,151,135,s["divide"]>0?1:0,s["fridge"]>0);
            if(s["divide"]>=2&&s["fridge"]==0)Container(a,s,151,100,1,false);
            // An open refrigerator with a shelf; the overnight box really moves inside it.
            a.FillRect(214,72,76,87,KitchenArt.Out);a.FillRect(216,74,72,83,Hex("#a5bfc8"));
            a.FillRect(221,79,61,71,Hex("#e1ebe6"));a.FillRect(222,121,59,3,Hex("#86a3a8"));
            if(s["fridge"]>0) Container(a,s,250,110,.7f,true);
            else {a.FillRect(288,76,10,78,Hex("#c3d4d4"));a.FillRect(291,105,3,17,Hex("#637e89"));}
            // Day/night window is a clock cue, never a substitute for player-controlled refrigeration.
            a.FillRect(228,82,48,17,s["night"]>0?Hex("#262e57"):Hex("#e9c47b"));
            a.Ellipse(249,89,5,5,s["night"]>0?Hex("#f5edc3"):Hex("#ffc85b"));
        }

        private static void Cutlet(PixelCanvas a,StewState s,float x,float y,float k,bool sliced,int stageOverride=-1)
        {
            int stage=stageOverride>=0?stageOverride:s["crumb"]>=1?3:s["eggcoat"]>=1?2:s["flour"]>=1?1:0;
            var ks=new KdState { FryMin=s["fry"],Cut=s["cutletcut"] };
            ks.B.Heat=-3.2f*Mathf.Log(Mathf.Max(.001f,1-(Mathf.Clamp(s["oiltemp"],20,199)-20)/180));
            float brown=s["fry"]/5*Mathf.Clamp(s["oiltemp"]/172,.5f,1.4f);
            if(sliced) KdGame.Sliced(a,ks,x,y,33*k,15*k,Mathf.RoundToInt(s["cutletcut"]),0);
            else FrArt.Coated(a,x,y,29*k,14*k,0,Katsudon.RawC,stage,brown,7);
        }

        private static void Coat(PixelCanvas a,StewState s)
        {
            for(int i=0;i<3;i++)
            {
                Color32 c=i==0?Hex("#faf2da"):i==1?Hex("#f3c752"):Hex("#d9b279");
                FrArt.Tray(a,66+i*94,107,84,43,i==0?0:i==1?1:2,1);
                for(int j=0;j<18;j++)a.FillRect(37+i*94+Hash(i,j)*57,96+Hash(j,i+12)*24,2,1,c);
            }
            for(int i=0;i<2;i++)
            {
                int stage=s["crumb"]>i?3:s["eggcoat"]>i?2:s["flour"]>i?1:0;
                float x=stage==3?254:stage==2?160:66;
                Cutlet(a,s,x+i*3,103+i*14,.75f-i*.05f,false,stage);
            }
            Pot(a,s,0,65,151,.45f,false);
        }

        private static void Fry(PixelCanvas a,StewState s,float time)
        {
            FrArt.Pot(a,126,106,60,24,21,s["oiltemp"],true,time,(c,ly,lr,lry)=>
            {
                if(s["cutletin"]>0&&s["lift"]==0) { Cutlet(c,s,107,ly,.7f,false); if(s["cutletin"]>1)Cutlet(c,s,148,ly+4,.7f,false); }
            });
            FrArt.Dial(a,31,148,s["oiltemp"]);
            FrArt.Tray(a,262,132,76,39,2,0);
            if(s["lift"]>0)Cutlet(a,s,259,128,.9f,false);
            else if(s["cutletin"]<2)Cutlet(a,s,261,127,.9f,false);
            Pot(a,s,time,258,84,.43f,false);
        }

        private static void RadishPrep(PixelCanvas a,StewState s,string key,float time)
        {
            bool boiling=key=="radishboil"||key=="eggboil";
            if(!boiling)Board(a);
            if(s["radishcut"]<3)
            {
                a.FillRect(50,102,50-s["radishcut"]*11,25,Hex("#e0debf"));
                a.Ellipse(51,114,10,13,Hex("#f4f2d7"));
            }
            for(int i=0;i<Mathf.Min(4,s["radishcut"]+1);i++)Radish(a,92+(i%2)*27,113+(i/2)*22,13,0,s["bevel"]>i?1:0);
            for(int i=0;i<Mathf.Min(7,s["bevel"]);i++)WedgePiece(a,157+i*4,138,3,Hex("#e6e3c4"),0,i);
            Egg(a,235,112,1,s["eggpeel"]>0?1:0,0); Egg(a,263,115,1,s["eggpeel"]>1?1:0,0);
            if(boiling)
            {
                // Boiling moves off the cutting board onto the burner, with prepared food on the right.
                for(int yy=86;yy<158;yy++)a.FillRect(19,yy,282,1,Hex(yy%25==0?"#70432b":"#a47049"));
                PuddingArt.Burner(a,96,135,40,13,true,time);
                PuddingArt.Saucepan(a,96,107,47,18,18,Hex("#c9d9c4"),.8f,.4f,time);
                if(key=="radishboil") {Radish(a,80,106,12,s["radishboil"]/10,1);Radish(a,108,107,12,s["radishboil"]/10,1);}
                else {Egg(a,82,106,.75f,0,0);Egg(a,108,106,.75f,0,0);}
                FrArt.Tray(a,251,122,78,42,2,0);
                if(key=="radishboil"){Egg(a,235,120,.8f,0,0);Egg(a,262,120,.8f,0,0);}
                else {Radish(a,238,120,13,s["radishboil"]/10,1);Radish(a,266,120,13,s["radishboil"]/10,1);}
            }
        }

        public static bool Transfer(PixelCanvas a,StewState s,string key,float t)
        {
            float x=Mathf.Lerp(254,key=="cutletplate"?90:126,t), y=110-Mathf.Sin(t*Mathf.PI)*35;
            switch(key)
            {
                case "potatoin": WedgePiece(a,x,y,10,Potato,0,2);break;
                case "carrotin": CarrotPiece(a,x,y,8,s.Dish=="C23",0);break;
                case "onionin": OnionSlice(a,x,y,11,0);break;
                case "meatin": Beef(a,x,y,1.1f,0,s.Dish=="C02");break;
                case "tendonin": case "tendonpot": Tendon(a,x,y,1.1f,s["tender"]/75);break;
                case "radishpot": Radish(a,x,y,13,s["radishboil"]/10,s["bevel"]);break;
                case "eggin": Egg(a,x,y,1,s["eggpeel"],0);break;
                case "roux":a.FillRect(x-7,y-4,14,8,Hex("#71472a"));a.FillRect(x-6,y-4,12,2,Hex("#a07445"));break;
                case "kombu":a.FillRect(x-14,y-7,28,14,Hex("#344535"));break;
                case "kombuout":
                    x=Mathf.Lerp(126,263,t);y=109-Mathf.Sin(t*Mathf.PI)*27;
                    a.FillRect(x-14,y-7,28,14,Hex("#344535"));break;
                case "cutletin": case "cutletplate": Cutlet(a,s,x,y,.8f,key=="cutletplate");break;
                case "lift": Cutlet(a,s,Mathf.Lerp(126,259,t),110-Mathf.Sin(t*Mathf.PI)*26,.8f,false);break;
                default:return false;
            }
            return true;
        }

        private static void TendonPrep(PixelCanvas a,StewState s,string key,float time)
        {
            PuddingArt.Burner(a,126,138,45,15,true,time);
            PuddingArt.Saucepan(a,126,106,55,22,20,s["freshwater"]>0?Hex("#d7d7b9"):Hex("#b8ada1"),.85f,.3f,time);
            if(s["tendonin"]>0) {Tendon(a,110,105,1.2f,s["tender"]/75);Tendon(a,142,110,1,s["tender"]/75);}
            FrArt.Tray(a,263,125,73,40,2,0);
            if(s["tendonin"]==0||key=="wash") {Tendon(a,254,122,1.2f,s["tender"]/75);Tendon(a,271,131,.9f,s["tender"]/75);}
            if(key=="wash")
            {
                a.FillRect(246,75,5,17,Hex("#a1b4b9"));a.FillRect(246,73,19,5,Hex("#d9e5e3"));
                a.FillRect(263,76,4,14,Hex("#9cb4bc"));a.FillRect(264,90,2,31,Hex("#b6d9d9"));
            }
            if(s["freshwater"]==0)
                for(int i=0;i<9;i++)a.Ellipse(94+i*7,98+(i%2)*9,3,1,Hex("#e5dfcb"));
        }

        private static void Dashi(PixelCanvas a,StewState s,float time)
        {
            Pot(a,s,time);
            float x=s["kombuout"]>0?263:126,y=s["kombuout"]>0?129:108;
            if(s["kombu"]>0)
            {
                for(int j=0;j<18;j++)a.FillRect(x-17+Mathf.Sin(j*.6f)*2,y-9+j,34,1,Hex(j%4==0?"#485342":"#2d3b30"));
            }
            FrArt.Tray(a,265,133,70,30,2,0);
            if(s["kombuout"]>0)
            {a.FillRect(247,123,34,17,Hex("#334234"));a.FillRect(250,125,2,13,Hex("#63705b"));}
            if(s["flakes"]>0&&s["strain"]==0)NekoMamma.Heap(a,126,108,35,9,16,.2f,0,time);
            if(s["strain"]>0&&s["flakes"]>0)
            {a.Ellipse(258,106,24,9,Hex("#a6b6b0"));for(int i=0;i<15;i++)a.FillRect(241+i*2,104,1,8,Hex("#617771"));}
        }

        public static void Scene(PixelCanvas a,StewState s,string view,string key,float time,float anim)
        {
            // A horizontal worktop continues behind every stove view; vessels never hang on the brick wall.
            for(int yy=85;yy<180;yy++)
            for(int xx=0;xx<320;xx++)
            {
                bool seam=yy%26==7;
                float light=.65f+(Hash(xx/7,yy/3)-.5f)*.15f+Mathf.Sin(xx*.04f+yy*.3f)*.04f;
                a.Blend(xx,yy,seam?Hex("#603824"):DongpoArt.Shade(Hex("#bd8754"),light,xx,yy));
            }
            switch(view)
            {
                case "prep": Prep(a,s,key,time,anim);break;
                case "cold": Cold(a,s,time);break;
                case "coat": Coat(a,s);break;
                case "fry": Fry(a,s,time);break;
                case "slice": Board(a);Cutlet(a,s,137,117,1.5f,true);Pot(a,s,time,266,101,.5f,false);break;
                case "radish": RadishPrep(a,s,key,time);break;
                case "tendon": TendonPrep(a,s,key,time);break;
                case "dashi": Dashi(a,s,time);break;
                case "serve":
                    Pot(a,s,time,259,108,.58f,false,Mathf.Max(.12f,1-s["ladle"]*.2f)); Served(a,s,time);break;
                case "odenserve": case "nikuserve":
                    if(s["plate"]>0) { Pot(a,s,time,263,96,.52f,false,Mathf.Max(.15f,1-s["ladle"]*.25f));Served(a,s,time); }
                    else Pot(a,s,time,126,108,1,view=="odenserve");break;
                default:
                    bool heat= !(view=="roux"&&s.Dish=="C02"&&s["off"]>0&&s["low"]==0) && !(s.Dish=="C23"&&s["off"]>0);
                    Pot(a,s,time,126,108,1,heat);
                    FrArt.Tray(a,263,126,78,40,2,0);
                    if(s["potatoin"]==0)WedgePiece(a,246,123,11,Potato,0,2);
                    if(s["carrotin"]==0)CarrotPiece(a,274,128,8,s.Dish=="C23",0);
                    if(s["onionin"]==0)OnionSlice(a,265,116,12,0);
                    if(s.Dish=="C05")
                    {
                        // These are reserved prep foods, not the curry vegetables from the shared tray.
                        FrArt.Tray(a,263,126,78,40,2,0);
                    }
                    if(view=="stew"&&s.Dish=="C05")
                    {if(s["radishpot"]==0)Radish(a,250,124,13,s["radishboil"]/10,s["bevel"]);if(s["tendonpot"]==0)Tendon(a,274,133,.9f,s["tender"]/75);}
                    if(view=="stew"&&s.Dish=="C23"&&s["lid"]>0)
                    { a.Ellipse(108,92,44,15,KitchenArt.Out);a.Ellipse(107,91,43,14,Hex("#a9b5b1"));a.Ellipse(104,88,37,9,Hex("#d6dfd6"));a.FillRect(98,76,15,7,Hex("#3d4544")); }
                    if(view=="season"&&s["skim"]<3)
                        for(int i=0;i<10-s["skim"]*3;i++)a.Ellipse(92+i*8,109+(i%2)*6,3,1,Hex("#e7d6b8"));
                    break;
            }
            if(view=="stew")KimchiJeonArt.Knob(a,30,151,Mathf.RoundToInt(s["fire"]));
        }

        public static void Served(PixelCanvas a,StewState s,float time)
        {
            // Same plate, portions, and scale in plating and result. Right edge stays left of result card.
            const float x=108,y=106;
            if(s.Curry)
            {
                GrArt.LongPlate(a,x,y+3,142,65);
                if(s["rice"]>0)RbArt.Rice(a,x-34,y-(s.Dish=="C27"?16:6),38,16,Mathf.Min(1.2f,s["rice"]/3));
                if(s["ladle"]>0)
                {
                    float rx=25+Mathf.Min(3,s["ladle"])*7, ry=14+Mathf.Min(3,s["ladle"])*2;
                    for(int yy=(int)(y-ry);yy<=y+ry;yy++)
                    for(int xx=(int)(x+20-rx);xx<=x+20+rx;xx++)
                    {
                        float e=Sq((xx-x-20)/rx)+Sq((yy-y)/ry);
                        if(e>1+(Vn(xx/7f,yy/5f)-.5f)*.15f)continue;
                        a.Blend(xx,yy,DongpoArt.Shade(CurryColor(s),.88f-(xx-x)/200f+(Hash(xx,yy)-.5f)*.09f,xx,yy));
                    }
                    Ingredients(a,s,x+27,y,.63f,true);
                    if(s["thicken"]>10) // Over-reduced curry leaves a visibly scorched ring.
                        for(int i=0;i<22;i++)a.FillRect(x+4+Hash(i,4)*49,y-8+Hash(2,i)*21,2,1,Hex("#462d20"));
                }
                if(s.Dish=="C27"&&s["cutletplate"]>0)Cutlet(a,s,x-20,y+3,1.05f,true);
                if(s["reheat"]>=5||s.Dish=="C27")JokbalTacoArt.Steam(a,x,y-23,63,.4f,time);
            }
            else
            {
                RbArt.Chawan(a,x,y-5,66,24,23,RbArt.Glaze.Celadon,0,0,default,c=>
                {
                    if(s["ladle"]>0)c.Ellipse(x,y-2,s.Dish=="C05"?58:48,s.Dish=="C05"?19:14,s.Dish=="C05"?Hex("#d5bd7d"):Hex("#ad7b3d"));
                    if(s["plate"]>0)Ingredients(c,s,x,y-8,s.Dish=="C05"?1.15f:1.25f,true);
                });
                if(s["plate"]>0)JokbalTacoArt.Steam(a,x,y-31,56,.35f,time);
            }
        }
    }
}
