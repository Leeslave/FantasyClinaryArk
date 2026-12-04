using UnityEngine;
using static FantasyClinaryArk.Px;
namespace FantasyClinaryArk
{
    internal static class MelonArt
    {
        private static readonly Color32 Out=KitchenArt.Out,Flesh=Hex("#d9e9a0"),Rind=Hex("#708356");
        public static void Half(PixelCanvas a,float x,float y,float k,float seed,float peel=0)
        {
            a.Ellipse(x,y+7*k,55*k,30*k,Out);
            for(int yy=-22;yy<=31;yy++)for(int xx=-55;xx<=55;xx++)
            {
                if(xx*xx/(55f*55)+yy*yy/(30f*30)>1)continue;
                bool peeled=xx<-55+110*Mathf.Clamp01(peel/4);
                Color32 c=DongpoArt.Shade(peeled?Flesh:Rind,.8f-yy*.007f,(int)x+xx,(int)y+yy);
                if(!peeled&&(xx+yy*2)%13==0)c=Hex("#c5c596");
                a.FillRect(x+xx*k,y+(yy+5)*k,Mathf.Max(1,k),Mathf.Max(1,k),c);
            }
            a.Ellipse(x,y-6*k,54*k,25*k,Hex("#a6bd6f"));a.Ellipse(x,y-7*k,49*k,21*k,Flesh);
            a.Ellipse(x,y-6*k,28*k,12*k,Hex("#9baf68"));a.Ellipse(x-2*k,y-8*k,25*k,10*k,Hex("#c3d28a"));
            for(int i=0;i<34*(1-Mathf.Clamp01(seed/4));i++)
            {float xx=(Hash(i,4)-.5f)*43,yy=(Hash(i,7)-.5f)*14;a.Ellipse(x+xx*k,y+(yy-6)*k,2*k,1*k,Hex("#eee0ad"));a.FillRect(x+(xx-1)*k,y+(yy-6)*k,1,1,Hex("#a58c53"));}
        }
        private static void Whole(PixelCanvas a,float x,float y)
        {
            for(int yy=-34;yy<=34;yy++)for(int xx=-40;xx<=40;xx++)
            {
                if(xx*xx/1600f+yy*yy/1156f>1)continue;
                var c=DongpoArt.Shade(Rind,.84f-xx*.003f-yy*.006f,(int)x+xx,(int)y+yy);
                if((xx+yy*2)%11==0||(xx-yy*2)%17==0)c=Hex("#c9c398");a.Blend((int)x+xx,(int)y+yy,c);
            }
            a.FillRect(x-2,y-40,4,8,Hex("#536449"));a.FillRect(x-9,y-40,13,3,Hex("#8c8554"));
        }
        public static void Bite(PixelCanvas a,float x,float y,float k,bool rind,float bad)
        {
            x=Mathf.Round(x);y=Mathf.Round(y);
            Color32 c=Mix(Flesh,Hex("#9b9e63"),Mathf.Clamp01(bad));
            int ix=Mathf.RoundToInt(x),iy=Mathf.RoundToInt(y);
            int r=Mathf.Max(2,Mathf.RoundToInt(10*k)),h=Mathf.Max(2,Mathf.RoundToInt(6*k));
            // A peeled crescent segment: curved inner flesh and a deeper juicy outer face, never a generic cube.
            for(int xx=-r;xx<=r;xx++)
            {
                float u=(float)xx/r;
                int top=Mathf.RoundToInt(-h+u*u*h*.9f),bottom=Mathf.RoundToInt(h-u*u*h*.7f);
                for(int yy=top;yy<=bottom;yy++)
                {
                    float l=yy<=top+2?1.05f:yy>bottom-3?.6f:.86f;
                    Color32 cc=DongpoArt.Shade(c,l,ix+xx,iy+yy);
                    if(rind&&yy>=bottom-1)cc=Rind;
                    a.Blend(ix+xx,iy+yy,cc);
                    if(yy==top+3&&xx%4==0)a.Blend(ix+xx,iy+yy,Hex("#eef0bb"));
                }
            }
        }

        private static void Pieces(PixelCanvas a,FinalState s,float x,float y,int n,float k=1)
        {
            int total=Mathf.Max(2,Mathf.RoundToInt(s["bite"])+2),columns=total>12?6:4;
            float pieceScale=k*Mathf.Sqrt(12f/Mathf.Max(12,total));
            float middle=total>12?(Mathf.CeilToInt((float)total/columns)-1)*.5f:1;
            for(int i=0;i<n;i++)Bite(a,x+((i%columns)-(columns-1)*.5f)*25*pieceScale+(i/columns%2)*3*pieceScale,
                y+(i/columns-middle)*15*pieceScale,pieceScale,s["peel"]<4,s["chill"]>120?.4f:0);
        }
        public static void Serve(PixelCanvas a,FinalState s,float x,float y)
        {
            FinalArt.Plate(a,x,y,69,31);int n=Mathf.Max(0,Mathf.RoundToInt(Mathf.Min(s["plate"]*4,s["bite"]+2)));
            Pieces(a,s,x,y-2,n);
            if(s["seed"]<4)for(int i=0;i<4-s["seed"];i++)a.Ellipse(x-15+i*8,y-10,2,1,Hex("#b49c62"));
        }
        public static void Scene(PixelCanvas a,FinalState s,string view,string key,float time,float act)
        {
            if(view=="meloncut")
            {
                FinalArt.Board(a);if(s["half"]==0)Whole(a,124,112);else Half(a,124,111,1,s["seed"]);
                a.Ellipse(255,133,25,9,Hex("#684b35"));for(int i=0;i<Mathf.Min(30,s["seed"]*7);i++)a.Ellipse(240+Hash(i,1)*30,128+Hash(i,2)*7,2,1,Hex("#dfd3a2"));
            }
            else if(s["cover"]>0&&s["plate"]==0)
                FinalArt.Fridge(a,206,78,()=>{FinalArt.Plate(a,238,131,25,12);Pieces(a,s,238,130,Mathf.RoundToInt(s["bite"])+2,.3f);a.FillRect(213,115,50,2,Hex("#d2dbcd"));},true);
            else if(s["bite"]==0)
            {
                FinalArt.Board(a);Half(a,122,110,1,s["seed"],s["peel"]);
                for(int i=0;i<Mathf.Min(6,s["peel"]);i++){FinalArt.Line(a,224+i*4,109,237+i*4,130,Rind,3);FinalArt.Line(a,224+i*4,109,237+i*4,130,Hex("#c0c789"));}
            }
            else
            {
                FinalArt.Plate(a,244,118,49,24);int n=Mathf.RoundToInt(s["bite"])+2;
                Pieces(a,s,244,117,Mathf.Max(0,n-Mathf.RoundToInt(s["plate"])*4),.65f);
                if(s["plate"]>0)Serve(a,s,101,117);else
                {
                    FinalArt.Board(a);Pieces(a,s,151,124,n,.9f);
                    if(n<12)Half(a,66,105,.38f+(12-n)*.025f,s["seed"],s["peel"]);
                }
            }
        }
        public static void Tool(PixelCanvas a,FinalState s,string view,string key,float time,float t)
        {
            if(key=="half"||key=="bite"||key=="peel")FinalArt.Knife(a,key=="bite"?93+s["bite"]%4*21:130,90-(t>=0?Mathf.Sin(t*Mathf.PI)*12:10));
            else if(t>=0&&key=="seed")
            {
                float x=Mathf.Lerp(124,251,t);DongpoArt.Spoon(a,x,93-Mathf.Sin(t*Mathf.PI)*16,Hex("#e1cf97"),0);
            }
            else if(t>=0&&key=="plate"){ for(int i=0;i<4;i++)Bite(a,Mathf.Lerp(239,102,t)+(i-1.5f)*12,91-Mathf.Sin(t*Mathf.PI)*15,.55f,s["peel"]<4,0); }
            else if(t<0)FinalArt.Arrow(a,125,78);
        }
    }
}
