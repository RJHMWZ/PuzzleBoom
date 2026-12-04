using System;
using System.Collections.Generic;
using UnityEngine;

namespace Bluzzle.Presentation
{
	public sealed class Motion : MonoBehaviour
	{
		private sealed class Track
		{
			public UnityEngine.Object Owner;

			public float Age;

			public float Duration;

			public float Delay;

			public Action<float> Sample;

			public Action Done;

			public bool Active = true;

			public bool UseScaledTime;
		}

		private readonly List<Track> tracks = new List<Track>();

		private readonly List<Track> frameTracks = new List<Track>();

		public bool GameplayPaused { get; set; }

		public void Animate(UnityEngine.Object owner, float seconds, Action<float> sample, Action done = null, float delay = 0f, bool useScaledTime = false)
		{
			tracks.Add(new Track
			{
				Owner = owner,
				Duration = Mathf.Max(0.001f, seconds),
				Sample = sample,
				Done = done,
				Delay = delay,
				UseScaledTime = useScaledTime
			});
		}

		public void Cancel(UnityEngine.Object owner)
		{
			foreach (Track t in tracks)
			{
				if (t.Owner == owner)
				{
					t.Active = false;
				}
			}
		}

		private void Update()
		{
			frameTracks.Clear();
			frameTracks.AddRange(tracks);
			foreach (Track t2 in frameTracks)
			{
				if (!t2.Active)
				{
					continue;
				}
				if (!t2.Owner)
				{
					t2.Active = false;
				}
				else
				{
					if (t2.UseScaledTime && GameplayPaused)
					{
						continue;
					}
					t2.Age += (t2.UseScaledTime ? Time.deltaTime : Time.unscaledDeltaTime);
					if (t2.Age < t2.Delay)
					{
						continue;
					}
					float p = Mathf.Clamp01((t2.Age - t2.Delay) / t2.Duration);
					try
					{
						t2.Sample(p);
						if (t2.Active && !(p < 1f))
						{
							t2.Active = false;
							t2.Done?.Invoke();
						}
					}
					catch (Exception error)
					{
						t2.Active = false;
						Debug.LogException(error, this);
					}
				}
			}
			tracks.RemoveAll((Track t) => !t.Active);
		}

		private void OnDisable()
		{
			foreach (Track t in tracks)
			{
				t.Active = false;
			}
			tracks.Clear();
		}

		public static float Cubic(float t)
		{
			return 1f - Mathf.Pow(1f - t, 3f);
		}

		public static float Back(float t)
		{
			float u = t - 1f;
			return 1f + 2.70158f * u * u * u + 1.70158f * u * u;
		}

		public static float Spring(float t)
		{
			return 1f - Mathf.Exp(-8f * t) * Mathf.Cos(12f * t);
		}
	}
}
