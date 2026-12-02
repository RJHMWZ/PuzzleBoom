using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
    // Scene templates keep authored visual changes separate from changing game data and callbacks.
    public sealed class ScenePresentation : MonoBehaviour
    {
        [Serializable] public sealed class Template
        {
            public string key;
            public Transform root;
            public List<Node> nodes=new List<Node>();
        }
        [Serializable] public sealed class Node
        {
            public Transform source;
            public string path;
            public Vector3 position,scale;
            public Quaternion rotation;
            public Vector2 anchorMin,anchorMax,pivot,size,anchored;
            public Color color,bottom;
            public float fontSize,radius;
            public string text;
        }
        public List<Template> templates=new List<Template>();
        public Template Find(string key)=>templates.Find(t=>t.key==key);
        public void Capture(string key,Transform root)
        {
            var template=new Template{key=key,root=root};templates.Add(template);
            CaptureNodes(template,root,"");
        }
        private void CaptureNodes(Template template,Transform node,string path)
        {
            var item=new Node{source=node,path=path,position=node.localPosition,rotation=node.localRotation,scale=node.localScale};
            if(node is RectTransform r){item.anchorMin=r.anchorMin;item.anchorMax=r.anchorMax;item.pivot=r.pivot;item.size=r.sizeDelta;item.anchored=r.anchoredPosition;}
            var graphic=node.GetComponent<Graphic>();if(graphic)item.color=graphic.color;
            var text=node.GetComponent<TMP_Text>();if(text){item.text=text.text;item.fontSize=text.fontSize;}
            var soft=node.GetComponent<SoftGraphic>();if(soft){item.radius=soft.radius;item.bottom=soft.bottom;}
            template.nodes.Add(item);
            for(int i=0;i<node.childCount;i++)CaptureNodes(template,node.GetChild(i),path==""?i.ToString():path+"/"+i);
        }
        public void Apply(string key,Transform destination)
        {
            var template=Find(key);if(template==null||!destination)return;
            foreach(var n in template.nodes)
            {
                if(!n.source)continue;
                // Preview roots are standalone Canvases. Their device-dependent transform
                // must never replace a runtime Page/overlay's unit-scale RectTransform.
                if(n.path==""&&!key.StartsWith("Board "))continue;
                var target=destination;
                if(key.StartsWith("Board ")&&n.path!="")
                {
                    if(!n.source.gameObject.activeSelf)continue;
                    target=null;
                    foreach(Transform child in destination)if(child.name==n.source.name&&child.gameObject.activeSelf){target=child;break;}
                }
                else if(n.path!="")foreach(var segment in n.path.Split('/')){int i=int.Parse(segment);if(i>=target.childCount){target=null;break;}target=target.GetChild(i);}
                if(!target)continue;
                var source=n.source;
                if(source.localScale!=n.scale)target.localScale=source.localScale;
                if(source.localRotation!=n.rotation)target.localRotation=source.localRotation;
                if(source is RectTransform a&&target is RectTransform b)
                {
                    if(a.anchorMin!=n.anchorMin)b.anchorMin=a.anchorMin;if(a.anchorMax!=n.anchorMax)b.anchorMax=a.anchorMax;
                    if(a.pivot!=n.pivot)b.pivot=a.pivot;if(a.sizeDelta!=n.size)b.sizeDelta=a.sizeDelta;
                    if(a.anchoredPosition!=n.anchored)b.anchoredPosition=a.anchoredPosition;
                }
                else if(source.localPosition!=n.position)target.localPosition=source.localPosition;
                var sg=source.GetComponent<Graphic>();var dg=target.GetComponent<Graphic>();if(sg&&dg&&sg.color!=n.color)dg.color=sg.color;
                var sourceArt=source.GetComponent<RawImage>();var targetArt=target.GetComponent<RawImage>();
                if(sourceArt&&targetArt){targetArt.texture=sourceArt.texture;targetArt.uvRect=sourceArt.uvRect;}
                var st=source.GetComponent<TMP_Text>();var dt=target.GetComponent<TMP_Text>();
                if(st&&dt){if(st.text!=n.text)dt.text=st.text;if(st.fontSize!=n.fontSize)dt.fontSize=st.fontSize;}
                var ss=source.GetComponent<SoftGraphic>();var ds=target.GetComponent<SoftGraphic>();
                if(ss&&ds){if(ss.radius!=n.radius)ds.radius=ss.radius;if(ss.bottom!=n.bottom)ds.bottom=ss.bottom;ds.SetVerticesDirty();}
                var surface=source.GetComponent<Bluzzle.Art.BlockSurface>();var other=target.GetComponent<Bluzzle.Art.BlockSurface>();
                if(surface&&other&&surface.OverrideLook)other.CopyLook(surface);
            }
        }
        public void HideTemplates(){var studies=transform.Find("Porcelain studies");if(studies)studies.gameObject.SetActive(false);foreach(var t in templates)if(t.root)t.root.gameObject.SetActive(false);}
    }
}
