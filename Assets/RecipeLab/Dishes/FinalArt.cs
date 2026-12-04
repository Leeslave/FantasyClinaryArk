using UnityEngine;
using static FantasyClinaryArk.Px;
namespace FantasyClinaryArk
{
    internal static class FinalArt
    {
        private static readonly Color32 Out=KitchenArt.Out;
        private static PixelSprite board;
        public static void Counter(PixelCanvas a)
        {
            for(int y=83;y<180;y++)for(int x=0;x<320;x++)a.Blend(x,y,y%27==3?Hex("#663c29"):DongpoArt.Shade(Hex("#b8865a"),.76f+(Hash(x/7,y/3)-.5f)*.13f,x,y));
        }
        public static void Board(PixelCanvas a)=>a.Blit(board??=KitchenArt.CuttingBoard(284,82),18,77);
        public static void Plate(PixelCanvas a,float x,float y,float rx,float ry)
        {
            a.Ellipse(x+2,y+5,rx,ry,Out);a.Ellipse(x,y+1,rx,ry,Hex("#819dac"));a.Ellipse(x,y,rx-2,ry-2,Hex("#304b60"));a.Ellipse(x,y-1,rx-5,ry-5,Hex("#223b50"));
        }
        public static void Line(PixelCanvas a,float x,float y,float xx,float yy,Color32 c,int width=1)
        {
            int n=Mathf.CeilToInt(Mathf.Max(Mathf.Abs(xx-x),Mathf.Abs(yy-y)));
            for(int i=0;i<=n;i++){float t=n>0?(float)i/n:0;a.FillRect(Mathf.Round(Mathf.Lerp(x,xx,t)),Mathf.Round(Mathf.Lerp(y,yy,t)),width,width,c);}
        }
        public static void Knife(PixelCanvas a,float x,float y)
        {
            a.FillRect(x-5,y-30,9,32,Out);a.FillRect(x-4,y-29,7,29,Hex("#a7bbc0"));a.FillRect(x-4,y-29,1,29,Hex("#e4e9d9"));
            a.FillRect(x-5,y-44,9,15,Out);a.FillRect(x-4,y-43,7,13,Hex("#704329"));a.FillRect(x-2,y-40,2,2,Hex("#bcc9c3"));
        }
        public static void Arrow(PixelCanvas a,float x,float y)=>a.Blit(KitchenArt.ArrowDown,x-3,y-9);
        public static void Scene(PixelCanvas a,FinalState s,string view,string key,float time,float act,bool holding)
        {
            Counter(a);
            if(s.Id=="B07")MelonArt.Scene(a,s,view,key,time,act);
            else if(s.Id=="C24")YakiArt.Scene(a,s,view,key,time,act);
            else CrabArt.Scene(a,s,view,key,time,act);
        }
        public static void Served(PixelCanvas a,FinalState s,float time)
        {
            if(s.Id=="B07")MelonArt.Serve(a,s,102,108);
            else if(s.Id=="C24")YakiArt.Serve(a,s,103,111,time);
            else CrabArt.Serve(a,s,101,104,time);
        }
        public static void Tool(PixelCanvas a,FinalState s,string view,string key,float time,float act,bool holding)
        {
            if(s.Id=="B07")MelonArt.Tool(a,s,view,key,time,act);
            else if(s.Id=="C24")YakiArt.Tool(a,s,view,key,time,act);
            else CrabArt.Tool(a,s,view,key,time,act);
        }
        public static void Fridge(PixelCanvas a,float x,float y,System.Action content,bool open)
        {
            a.FillRect(x-1,y-1,69,79,Out);a.FillRect(x,y,67,77,Hex("#a5bbb8"));a.FillRect(x+5,y+5,57,66,Hex("#758d91"));
            if(open){content();a.FillRect(x+64,y,7,78,Hex("#cfdbd3"));}
            else {a.FillRect(x+2,y+2,63,73,Hex("#c3d1c8"));a.FillRect(x+52,y+26,3,19,Hex("#7b9391"));}
        }
    }
}
