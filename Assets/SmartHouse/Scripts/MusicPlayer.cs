using TMPro;
using UnityEngine;

namespace SmartHouse
{
    // The study PC: E plays / pauses the song on both desk speakers (kept in sync) and shows the state on the monitor.
    public class MusicPlayer : MonoBehaviour, IInteractable
    {
        [SerializeField] AudioSource[] speakers;
        [SerializeField] TMP_Text screenLabel;
        [SerializeField] Transform[] speakerCones;
        [SerializeField] string songTitle = "Song";
        [SerializeField] float conePulse = 0.6f;

        readonly float[] samples = new float[256];
        float[] coneRest;
        bool started;

        public bool IsPlaying { get; private set; }
        public string Prompt => IsPlaying ? "Press E to Pause Music" : "Press E to Play Music";

        void Start()
        {
            coneRest = new float[speakerCones != null ? speakerCones.Length : 0];
            for (int i = 0; i < coneRest.Length; i++) if (speakerCones[i] != null) coneRest[i] = speakerCones[i].localScale.y;
            RefreshScreen();
        }

        public string Interact()
        {
            if (speakers == null || speakers.Length == 0) return null;
            if (IsPlaying)
            {
                foreach (var s in speakers) if (s != null) s.Pause();
                IsPlaying = false;
            }
            else
            {
                if (!started)
                {
                    // One shared DSP start time keeps the two speakers sample-aligned.
                    double t = AudioSettings.dspTime + 0.1;
                    foreach (var s in speakers) if (s != null) s.PlayScheduled(t);
                    started = true;
                }
                else foreach (var s in speakers) if (s != null) s.UnPause();
                IsPlaying = true;
            }
            RefreshScreen();
            return IsPlaying ? $"Playing: {songTitle}" : "Music Paused";
        }

        void Update()
        {
            if (coneRest == null || coneRest.Length == 0) return;
            float level = 0f;
            if (IsPlaying && speakers[0] != null)
            {
                speakers[0].GetOutputData(samples, 0);
                float sum = 0f;
                for (int i = 0; i < samples.Length; i++) sum += samples[i] * samples[i];
                level = Mathf.Sqrt(sum / samples.Length);
            }
            float s = 1f + Mathf.Clamp01(level * 4f) * conePulse;
            // Cones are flattened cylinders whose local y is their depth: push them out with the music's loudness.
            for (int i = 0; i < coneRest.Length; i++)
            {
                var c = speakerCones[i];
                if (c != null) c.localScale = new Vector3(c.localScale.x, Mathf.Lerp(c.localScale.y, coneRest[i] * s, 0.5f), c.localScale.z);
            }
        }

        void RefreshScreen()
        {
            if (screenLabel == null) return;
            screenLabel.text = IsPlaying ? $"<size=70%>NOW PLAYING</size>\n<b>{songTitle}</b>\n<color=#5CFF6A>|| playing</color>"
                                         : $"<size=70%>MUSIC</size>\n<b>{songTitle}</b>\n<color=#FFCC4D>> paused</color>";
        }
    }
}
