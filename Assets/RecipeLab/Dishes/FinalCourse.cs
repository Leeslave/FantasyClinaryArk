using System;
using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    internal sealed class FinalState
    {
        private readonly Dictionary<string,float> values = new Dictionary<string,float>();
        public readonly string Id;
        public Action Changed;
        public FinalState(string id) => Id=id;
        public float this[string key] { get => values.TryGetValue(key,out float v)?v:0; set {values[key]=value;Changed?.Invoke();} }
        public void Reset(){values.Clear();Changed?.Invoke();}
        public string Summary() => Id=="B07"?$"멜론 · 씨 제거 {Mathf.Min(100,this["seed"]/4*100):0}% · {Mathf.Min(this["plate"]*4,this["bite"]+2):0}조각 · 냉장 {this["chill"]:0}분":
            Id=="C24"?$"면 150g · 물 {this["water"]:0}큰술 · 소스 {this["sauce"]:0}큰술 · 볶기 {this["toss"]:0.#}초":
            $"자숙게 450g · 데우기 {this["steam"]:0.#}분 · 열린 다리 {Mathf.Min(6,this["snip"]):0}개";

    }

    internal static class FinalCourse
    {
        public static PotatoKitchen.CustomCourse Create(Recipe r,string name,string good,string bad,Func<FinalState,PotatoKitchen.StepDef[]> steps)
        {
            var s=new FinalState(r.Id);
            var c=new PotatoKitchen.CustomCourse {Dish=name,Stage=r.Id,FinishLabel="완성된 요리 보기",GoodLine=good,BadLine=bad};
            s.Changed=()=>c.Measure=s.Summary();c.Reset=s.Reset;c.DrawResult=(a,k)=>FinalArt.Served(a,s,k.Time);c.Steps=steps(s);c.Measure=s.Summary();return c;
        }
        public static PotatoKitchen.StepDef Step(FinalState s,string name,string desc,string hint,string clue,string view,bool stove,params Phase[] phases)=>
            new PotatoKitchen.StepDef {Name=name,Desc=desc,Hint=hint,Clue=clue,Stove=stove,Time=Mathf.Max(35,phases.Length*11),
                Demo=phases.Length==1&&phases[0].Kind==PhaseKind.Hold?PotatoKitchen.Demo.Hold:PotatoKitchen.Demo.Tap,
                Make=k=>new FinalGame(k,s,view,hint,phases)};
        public static Phase C(FinalState s,string key,string label,int lo=1,int hi=1,string unit="번",Sfx sound=Sfx.Tap)=>new Phase
        {Key=key,Label=label,Lo=lo,Hi=hi,Max=Mathf.Max(4,hi*2+2),Zone=$"{lo}~{hi}{unit}",Sound=sound,Act=.35f,Set=v=>s[key]=v,
            Text=v=>$"{v:0}{unit}",Note=v=>v<lo?label+" 부족해요":label+" 너무 많아요"};
        public static Phase W(FinalState s,string key,string label,float lo,float hi,string unit="분",float rate=-1)=>new Phase
        {Key=key,Label=label,Kind=PhaseKind.Timed,Lo=lo,Hi=hi,Max=hi*1.8f+1,Rate=rate>0?rate:(lo+hi)/12,Weight=2,Zone=$"{lo:0.#}~{hi:0.#}{unit}",
            Sound=Sfx.Tick,Set=v=>s[key]=v,Text=v=>$"{v:0.#}{unit} · "+(v<lo?"아직이에요":v<=hi?"지금이에요":"너무 오래예요"),
            Note=v=>v<lo?label+" 너무 짧아요":label+" 너무 오래예요",Shout="지금 멈춰요!"};
        public static Phase H(FinalState s,string key,string label,float lo,float hi,float rate,string unit)=>new Phase
        {Key=key,Label=label,Kind=PhaseKind.Hold,Lo=lo,Hi=hi,Max=hi*2,Rate=rate,Zone=$"{lo}~{hi}{unit}",Weight=2,
            Set=v=>s[key]=v,Text=v=>$"{v:0}{unit} · "+(v<lo?"계속 움직여요":v<=hi?"손을 떼요":"너무 오래 했어요"),Note=v=>v<lo?"양이 아직 부족해요":"너무 많이 했어요"};
    }

    internal sealed class FinalGame:PhaseGame
    {
        private readonly FinalState s;
        private readonly string view,hint;
        public FinalGame(KitchenContext k,FinalState state,string scene,string help,Phase[] phases):base(k)
        {
            s=state;view=scene;hint=help;
            foreach(Phase p in phases)Add(new Phase {Key=p.Key,Label=p.Label,Kind=p.Kind,Lo=p.Lo,Hi=p.Hi,Max=p.Max,Rate=p.Rate,
                Weight=p.Weight,Zone=p.Zone,Sound=p.Sound,Act=p.Act,Text=p.Text,Set=p.Set,Note=p.Note,Shout=p.Shout});
        }
        protected override string Hint=>hint;
        protected override string GoodNote()=>"재료의 모양과 양, 시간을 맞췄어요.";
        protected override void Commit()=>s.Changed?.Invoke();
        protected override void Tick(float dt)
        {
            if(!Finished&&Cur.Kind==PhaseKind.Hold&&Holding&&Mathf.FloorToInt(Cur.Value)!=Mathf.FloorToInt(Cur.Value-dt*Cur.Rate))K.Play(Sfx.Stir);
        }
        public override void Skip(){foreach(Phase p in Phases){p.Value=p.Counted?p.Lo:(p.Lo+p.Hi)/2;p.Set?.Invoke(p.Value);}}
        public override void Art(PixelCanvas a)=>FinalArt.Scene(a,s,view,Finished?"":Cur.Key,K.Time,Acting?T:-1,Holding);
        public override void ArtTop(PixelCanvas a)
        {
            if(Done||Finished)return;
            if(Cur.Kind==PhaseKind.Timed){TacoGame.Clock(a,32,78,Cur.Value);return;}
            FinalArt.Tool(a,s,view,Cur.Key,K.Time,Acting?T:-1,Holding);
        }
    }
}
