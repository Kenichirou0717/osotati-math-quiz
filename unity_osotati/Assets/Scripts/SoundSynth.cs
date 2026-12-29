using UnityEngine;

namespace Osotati
{
    public class SoundSynth : MonoBehaviour
    {
        private AudioSource _source;
        private AudioSource _chimeSource;
        public bool Enabled { get; set; } = true;

        private AudioClip _click;
        private AudioClip _panel;
        private AudioClip _correct;
        private AudioClip _wrong;
        private AudioClip _magic;
        private AudioClip _skill;
        private AudioClip _victory;
        private AudioClip _chime;

        private void Awake()
        {
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;

            _chimeSource = gameObject.AddComponent<AudioSource>();
            _chimeSource.playOnAwake = false;
            _chimeSource.volume = 0.85f;
            _chime = Resources.Load<AudioClip>("Audio/chime");

            _click = MakeTone(new[] { 660f }, new[] { 0.06f }, 0.18f);
            _panel = MakeTone(new[] { 523.25f, 783.99f }, new[] { 0.07f, 0.1f }, 0.2f);
            _correct = MakeTone(new[] { 880f, 1174.66f }, new[] { 0.11f, 0.24f }, 0.24f);
            _wrong = MakeTone(new[] { 190f, 145f }, new[] { 0.14f, 0.22f }, 0.22f, true);
            _magic = MakeSweep(920f, 240f, 0.24f, 0.25f);
            _skill = MakeTone(new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, new[] { 0.07f, 0.07f, 0.07f, 0.22f }, 0.22f);
            _victory = MakeTone(new[] { 523.25f, 659.25f, 783.99f, 1046.5f, 987.77f, 1046.5f }, new[] { 0.1f, 0.1f, 0.12f, 0.15f, 0.11f, 0.35f }, 0.25f);
        }

        public void PlayClick() => Play(_click);
        public void PlayPanel() => Play(_panel);
        public void PlayCorrect() => Play(_correct);
        public void PlayWrong() => Play(_wrong);
        public void PlayMagic() => Play(_magic);
        public void PlaySkill() => Play(_skill);
        public void PlayVictory() => Play(_victory);

        public void PlayChime()
        {
            if (Enabled && _chime != null && _chimeSource != null)
            {
                _chimeSource.Stop();
                _chimeSource.clip = _chime;
                _chimeSource.Play();
            }
        }

        public void StopChime()
        {
            if (_chimeSource != null && _chimeSource.isPlaying)
            {
                _chimeSource.Stop();
            }
        }

        private void Play(AudioClip clip)
        {
            if (Enabled && clip != null && _source != null)
            {
                _source.PlayOneShot(clip);
            }
        }

        private static AudioClip MakeTone(float[] freqs, float[] durs, float vol, bool saw = false)
        {
            const int sr = 44100;
            float totalDur = 0f;
            foreach (float d in durs) totalDur += d;
            int samples = Mathf.CeilToInt(sr * totalDur);
            float[] data = new float[samples];

            int offset = 0;
            for (int n = 0; n < freqs.Length; n++)
            {
                int count = Mathf.Min(Mathf.CeilToInt(sr * durs[n]), samples - offset);
                float f = freqs[n];
                for (int i = 0; i < count; i++)
                {
                    float t = (float)i / sr;
                    float env = Mathf.Min(1f, i / (sr * 0.01f)) * (1f - (float)i / count);
                    float phase = (t * f) % 1f;
                    float wave = saw ? (2f * phase - 1f) : Mathf.Sin(2f * Mathf.PI * f * t);
                    data[offset + i] = wave * env * vol;
                }
                offset += count;
            }

            AudioClip clip = AudioClip.Create("sfx", samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip MakeSweep(float startFreq, float endFreq, float dur, float vol)
        {
            const int sr = 44100;
            int samples = Mathf.CeilToInt(sr * dur);
            float[] data = new float[samples];
            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float u = (float)i / samples;
                float f = Mathf.Lerp(startFreq, endFreq, u);
                phase += 2f * Mathf.PI * f / sr;
                float env = (1f - u) * Mathf.Min(1f, i / (sr * 0.015f));
                data[i] = Mathf.Sin(phase) * env * vol;
            }
            AudioClip clip = AudioClip.Create("sweep", samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
