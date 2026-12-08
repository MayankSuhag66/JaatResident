using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SmartHouse
{
    // On-screen "Jaat phone": P slides it up/down; its music app plays / pauses / seeks the song through a 2D audio source.
    public class JaatPhone : MonoBehaviour
    {
        [SerializeField] RectTransform phone;
        [SerializeField] Vector2 shownPos = new Vector2(-60f, 40f);
        [SerializeField] Vector2 hiddenPos = new Vector2(-60f, -820f);
        [SerializeField] float slideTime = 0.35f;
        [SerializeField] AudioSource music;
        [SerializeField] Button playButton, backButton, forwardButton;
        [SerializeField] GameObject playIcon, pauseIcon;
        [SerializeField] Image progressFill;
        [SerializeField] TMP_Text clockLabel, elapsedLabel, totalLabel, stateLabel;
        [SerializeField] float skipSeconds = 10f;

        float t;           // 0 hidden .. 1 shown
        bool open, started;
        int lastClockMinute = -1, lastElapsed = -1;

        public bool IsOpen => open;
        public bool IsPlaying { get; private set; }
        public float Shown => t;

        void Awake()
        {
            if (playButton != null) playButton.onClick.AddListener(TogglePlay);
            if (backButton != null) backButton.onClick.AddListener(() => Skip(-skipSeconds));
            if (forwardButton != null) forwardButton.onClick.AddListener(() => Skip(skipSeconds));
            if (phone != null) { phone.anchoredPosition = hiddenPos; phone.gameObject.SetActive(false); }
            if (totalLabel != null && music != null && music.clip != null) totalLabel.text = Format(music.clip.length);
            RefreshPlayState();
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.pKey.wasPressedThisFrame) SetOpen(!open);

            float target = open ? 1f : 0f;
            if (!Mathf.Approximately(t, target) && phone != null)
            {
                t = Mathf.MoveTowards(t, target, Time.unscaledDeltaTime / slideTime);
                phone.anchoredPosition = Vector2.LerpUnclamped(hiddenPos, shownPos, Ease(t));
                if (t <= 0f) phone.gameObject.SetActive(false);
            }
            if (phone == null || !phone.gameObject.activeSelf) return;

            var now = System.DateTime.Now;
            if (clockLabel != null && now.Minute != lastClockMinute) { lastClockMinute = now.Minute; clockLabel.text = now.ToString("HH:mm"); }
            if (music != null && music.clip != null)
            {
                float len = music.clip.length, pos = music.time;
                if (progressFill != null) progressFill.fillAmount = len > 0f ? pos / len : 0f;
                int sec = Mathf.FloorToInt(pos);
                if (elapsedLabel != null && sec != lastElapsed) { lastElapsed = sec; elapsedLabel.text = Format(pos); }
            }
        }

        public void SetOpen(bool value)
        {
            open = value;
            FirstPersonController.UIOpen = value; // free the mouse for the phone, stop mouse-look
            Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = value;
            if (value && phone != null) phone.gameObject.SetActive(true);
        }

        public void TogglePlay()
        {
            if (music == null || music.clip == null) return;
            if (IsPlaying) music.Pause();
            else if (!started) { music.Play(); started = true; }
            else music.UnPause();
            IsPlaying = !IsPlaying;
            RefreshPlayState();
        }

        public void Skip(float seconds)
        {
            if (music == null || music.clip == null) return;
            music.time = Mathf.Clamp(music.time + seconds, 0f, music.clip.length - 0.05f);
        }

        void RefreshPlayState()
        {
            if (playIcon != null) playIcon.SetActive(!IsPlaying);
            if (pauseIcon != null) pauseIcon.SetActive(IsPlaying);
            if (stateLabel != null) stateLabel.text = IsPlaying ? "NOW PLAYING" : "PAUSED";
        }

        static float Ease(float x) => 1f - Mathf.Pow(1f - x, 3f);
        static string Format(float s) => $"{Mathf.FloorToInt(s / 60f)}:{Mathf.FloorToInt(s % 60f):00}";
    }
}
