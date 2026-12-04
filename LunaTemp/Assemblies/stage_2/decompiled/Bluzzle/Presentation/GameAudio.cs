using System;
using UnityEngine;

namespace Bluzzle.Presentation
{
	public sealed class GameAudio : MonoBehaviour
	{
		private AudioClip[] tracks;

		private AudioClip[] clips;

		private AudioSource current;

		private AudioSource next;

		private AudioSource[] voices;

		private int voice;

		private float fade = 1f;

		private float fadeSeconds = 1f;

		private bool paused;

		private string playing;

		public bool MusicEnabled { get; private set; }

		public bool SoundEnabled { get; private set; }

		public bool Vibration { get; private set; }

		public void Initialize(AudioClip[] music, AudioClip[] sounds)
		{
			tracks = music;
			clips = sounds;
			MusicEnabled = PlayerPrefs.GetInt("Bluzzle.Music", 1) != 0;
			SoundEnabled = PlayerPrefs.GetInt("Bluzzle.Sound", 1) != 0;
			Vibration = PlayerPrefs.GetInt("Bluzzle.Vibration", 1) != 0;
			current = MakeSource("Music A");
			next = MakeSource("Music B");
			AudioSource audioSource = current;
			bool loop = (next.loop = true);
			audioSource.loop = loop;
			voices = new AudioSource[12];
			for (int i = 0; i < voices.Length; i++)
			{
				voices[i] = MakeSource("SFX " + i);
			}
		}

		private AudioSource MakeSource(string title)
		{
			GameObject node = new GameObject(title);
			node.transform.SetParent(base.transform, false);
			AudioSource source = node.AddComponent<AudioSource>();
			source.playOnAwake = false;
			return source;
		}

		private AudioClip Find(AudioClip[] source, string name)
		{
			return Array.Find(source, (AudioClip c) => (bool)c && c.name == name);
		}

		public void Music(string name, bool loop = true, float seconds = 0.6f)
		{
			if (!(playing == name))
			{
				AudioClip clip = Find(tracks, name);
				if ((bool)clip)
				{
					playing = name;
					AudioSource swap = current;
					current = next;
					next = swap;
					next.Stop();
					next.clip = clip;
					next.loop = loop;
					next.volume = 0f;
					next.Play();
					fade = 0f;
					fadeSeconds = Mathf.Max(0.05f, seconds);
				}
			}
		}

		public void Sfx(string name, float pitch = 1f, float volume = 1f)
		{
			if (Application.isPlaying && SoundEnabled && voices != null)
			{
				AudioClip clip = Find(clips, name);
				if ((bool)clip)
				{
					AudioSource source = voices[voice++ % voices.Length];
					source.Stop();
					source.clip = clip;
					source.pitch = pitch;
					source.volume = volume;
					source.Play();
				}
			}
		}

		public void SetMusic(bool value)
		{
			MusicEnabled = value;
			PlayerPrefs.SetInt("Bluzzle.Music", value ? 1 : 0);
		}

		public void SetSound(bool value)
		{
			SoundEnabled = value;
			PlayerPrefs.SetInt("Bluzzle.Sound", value ? 1 : 0);
		}

		public void SetVibration(bool value)
		{
			Vibration = value;
			PlayerPrefs.SetInt("Bluzzle.Vibration", value ? 1 : 0);
		}

		public void SetPaused(bool value)
		{
			paused = value;
		}

		public void Haptic()
		{
			if (Vibration)
			{
			}
		}

		private void Update()
		{
			if ((bool)current)
			{
				fade = Mathf.Min(1f, fade + Time.unscaledDeltaTime / fadeSeconds);
				float volume = ((!MusicEnabled) ? 0f : (paused ? 0.12f : 0.28f));
				current.volume = (1f - fade) * volume;
				next.volume = fade * volume;
				if (fade >= 1f && current.isPlaying)
				{
					current.Stop();
				}
			}
		}

		private void OnApplicationPause(bool value)
		{
			if (value)
			{
				PlayerPrefs.Save();
			}
		}
	}
}
