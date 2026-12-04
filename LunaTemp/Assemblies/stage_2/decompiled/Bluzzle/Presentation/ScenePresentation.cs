using System;
using System.Collections.Generic;
using Bluzzle.Art;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Bluzzle.Presentation
{
	public sealed class ScenePresentation : MonoBehaviour
	{
		[Serializable]
		public sealed class Template
		{
			public string key;

			public Transform root;

			public List<Node> nodes = new List<Node>();
		}

		[Serializable]
		public sealed class Node
		{
			public Transform source;

			public string path;

			public Vector3 position;

			public Vector3 scale;

			public Quaternion rotation;

			public Vector2 anchorMin;

			public Vector2 anchorMax;

			public Vector2 pivot;

			public Vector2 size;

			public Vector2 anchored;

			public Color color;

			public Color bottom;

			public float fontSize;

			public float radius;

			public string text;
		}

		public List<Template> templates = new List<Template>();

		public Template Find(string key)
		{
			return templates.Find((Template t) => t.key == key);
		}

		public void Apply(string key, Transform destination)
		{
			Template template = Find(key);
			if (template == null || !destination)
			{
				return;
			}
			foreach (Node j in template.nodes)
			{
				if (!j.source || (j.path == "" && !key.StartsWith("Board ")))
				{
					continue;
				}
				Transform target = destination;
				if (key.StartsWith("Board ") && j.path != "")
				{
					if (!j.source.gameObject.activeSelf)
					{
						continue;
					}
					target = null;
					foreach (Transform child in destination)
					{
						if (child.name == j.source.name && child.gameObject.activeSelf)
						{
							target = child;
							break;
						}
					}
				}
				else if (j.path != "")
				{
					string[] array = j.path.Split('/');
					foreach (string segment in array)
					{
						int i = int.Parse(segment);
						if (i >= target.childCount)
						{
							target = null;
							break;
						}
						target = target.GetChild(i);
					}
				}
				if (!target)
				{
					continue;
				}
				Transform source = j.source;
				if (source.localScale != j.scale)
				{
					target.localScale = source.localScale;
				}
				if (source.localRotation != j.rotation)
				{
					target.localRotation = source.localRotation;
				}
				if (source is RectTransform a && target is RectTransform b)
				{
					if (a.anchorMin != j.anchorMin)
					{
						b.anchorMin = a.anchorMin;
					}
					if (a.anchorMax != j.anchorMax)
					{
						b.anchorMax = a.anchorMax;
					}
					if (a.pivot != j.pivot)
					{
						b.pivot = a.pivot;
					}
					if (a.sizeDelta != j.size)
					{
						b.sizeDelta = a.sizeDelta;
					}
					if (a.anchoredPosition != j.anchored)
					{
						b.anchoredPosition = a.anchoredPosition;
					}
				}
				else if (source.localPosition != j.position)
				{
					target.localPosition = source.localPosition;
				}
				Graphic sg = source.GetComponent<Graphic>();
				Graphic dg = target.GetComponent<Graphic>();
				if ((bool)sg && (bool)dg && sg.color != j.color)
				{
					dg.color = sg.color;
				}
				RawImage sourceArt = source.GetComponent<RawImage>();
				RawImage targetArt = target.GetComponent<RawImage>();
				if ((bool)sourceArt && (bool)targetArt)
				{
					targetArt.texture = sourceArt.texture;
					targetArt.uvRect = sourceArt.uvRect;
				}
				TMP_Text st = source.GetComponent<TMP_Text>();
				TMP_Text dt = target.GetComponent<TMP_Text>();
				if ((bool)st && (bool)dt)
				{
					if (st.text != j.text)
					{
						dt.text = st.text;
					}
					if (st.fontSize != j.fontSize)
					{
						dt.fontSize = st.fontSize;
					}
				}
				SoftGraphic ss = source.GetComponent<SoftGraphic>();
				SoftGraphic ds = target.GetComponent<SoftGraphic>();
				if ((bool)ss && (bool)ds)
				{
					if (ss.radius != j.radius)
					{
						ds.radius = ss.radius;
					}
					if (ss.bottom != j.bottom)
					{
						ds.bottom = ss.bottom;
					}
					ds.SetVerticesDirty();
				}
				BlockSurface surface = source.GetComponent<BlockSurface>();
				BlockSurface other = target.GetComponent<BlockSurface>();
				if ((bool)surface && (bool)other && surface.OverrideLook)
				{
					other.CopyLook(surface);
				}
			}
		}

		public void HideTemplates()
		{
			foreach (Template t in templates)
			{
				if ((bool)t.root)
				{
					t.root.gameObject.SetActive(false);
				}
			}
		}
	}
}
