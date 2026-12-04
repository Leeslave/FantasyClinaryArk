using UnityEngine;
using UnityEngine.UI;

namespace FantasyClinaryArk
{
    internal interface IFlowConfirm
    {
        bool CanConfirm { get; }
        string ConfirmLabel { get; }
        void ConfirmFlow();
    }

    /// <summary>Explicit optional/variable amount confirmation replaces inactivity as an input.</summary>
    internal sealed class RecipeFlowConfirm
    {
        private GameObject root;
        private Text label;
        internal void Apply(PotatoKitchen kitchen)
        {
            var choice = kitchen?.PilotGame as IFlowConfirm;
            bool visible = kitchen != null && kitchen.PilotMode == "Play" && choice != null && choice.CanConfirm;
            if(!visible) { if(root != null) root.SetActive(false); return; }
            if(root == null)
            {
                var fontSource=kitchen.GetComponentInChildren<Text>(true);
                root=new GameObject("Recipe explicit completion",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image),typeof(Button));
                var rt=(RectTransform)root.transform; rt.SetParent(kitchen.transform,false);
                rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(0,1);
                rt.anchoredPosition=new Vector2(420,-648); rt.sizeDelta=new Vector2(440,48);
                var face=root.GetComponent<Image>(); face.color=new Color32(116,66,39,255); face.raycastTarget=true;
                var button=root.GetComponent<Button>(); button.targetGraphic=face;
                button.onClick.AddListener(()=> { var current=kitchen.PilotGame as IFlowConfirm; if(kitchen.PilotMode=="Play" && current?.CanConfirm==true) current.ConfirmFlow(); });
                var textObject=new GameObject("Completion label",typeof(RectTransform),typeof(CanvasRenderer),typeof(Text));
                label=textObject.GetComponent<Text>(); var tr=(RectTransform)textObject.transform; tr.SetParent(rt,false);
                tr.anchorMin=Vector2.zero; tr.anchorMax=Vector2.one; tr.offsetMin=Vector2.zero; tr.offsetMax=Vector2.zero;
                label.font=fontSource.font; label.fontSize=21; label.fontStyle=FontStyle.Bold;
                label.alignment=TextAnchor.MiddleCenter; label.color=new Color32(255,239,201,255); label.raycastTarget=false;
            }
            root.SetActive(true); root.transform.SetAsLastSibling(); label.text=choice.ConfirmLabel;
        }
    }
}
