using UnityEngine;

namespace Demolition.Run
{
    /// <summary>
    /// The sound of things breaking: a crunch per destroyed block (pitched by material, a
    /// clang for metal), a creak when a support starts to give way, a rumble per collapse scaled
    /// by its size, the same crunches louder for the background pieces that come down with it,
    /// and a zap when a building's power fails. Clips are synthesised
    /// once (<see cref="SynthSound"/>); a small pool of 2D sources plays them.
    /// </summary>
    public sealed class RunAudio : MonoBehaviour
    {
        private const int Voices = 8;
        /// <summary>A dynamite blast destroys many blocks at once: only this many crunches play.</summary>
        private const int MaxPerFrame = 3;
        /// <summary>Seconds between the crunches of background pieces: a collapse brings down dozens.</summary>
        private const float BackgroundGap = 0.06f;
        /// <summary>Against a block's crunch: about as loud to the ear as a punch, so it carries over the rumble.</summary>
        private const float BackgroundLoudness = 1.5f;

        [SerializeField, Range(0f, 1f)] private float volume = 0.6f;

        private static AudioClip[] _crunches;
        private static AudioClip _clang;
        private static AudioClip _rumble;
        private static AudioClip _zap;
        private static AudioClip _creak;
        private AudioSource[] _voices;
        private AudioSource _rumbleVoice;
        private AudioSource _creakVoice;
        private float _rumbleSize;
        private int _next;
        private int _frame;
        private int _playedThisFrame;
        private float _nextBackground;

        private void Awake()
        {
            if (_crunches == null)
            {
                _crunches = new[]
                {
                    Clip("Crunch0", SynthSound.Crunch(0.22f, 0.2f, 1)),
                    Clip("Crunch1", SynthSound.Crunch(0.18f, 0.35f, 2)),
                    Clip("Crack", SynthSound.Crunch(0.12f, 0.8f, 3)),
                };
                _clang = Clip("Clang", SynthSound.Clang(0.45f, 310f, 4));
                _rumble = Clip("Rumble", SynthSound.Rumble(1.6f, 5));
                _zap = Clip("Zap", SynthSound.Noise(0.3f, 6, 0.95f, 0.6f, highPass: true, grain: 0.6f, decay: 5f));
                _creak = Clip("Creak", SynthSound.Creak(StructureDefaults.GroanSeconds, 7));
            }
            _rumbleVoice = gameObject.AddComponent<AudioSource>();
            _rumbleVoice.playOnAwake = false;
            _creakVoice = gameObject.AddComponent<AudioSource>();
            _creakVoice.playOnAwake = false;
            _voices = new AudioSource[Voices];
            for (int i = 0; i < Voices; i++)
            {
                _voices[i] = gameObject.AddComponent<AudioSource>();
                _voices[i].playOnAwake = false;
            }
        }

        private void OnEnable()
        {
            DestructionEvents.BlockDestroyed += OnBlockDestroyed;
            DestructionEvents.Collapsed += OnCollapsed;
            DestructionEvents.Creaked += OnCreaked;
            Generation.BuildingLights.PowerWentOut += OnPowerWentOut;
            Generation.BackgroundPiece.Broke += OnBackgroundBroke;
        }

        private void OnDisable()
        {
            DestructionEvents.BlockDestroyed -= OnBlockDestroyed;
            DestructionEvents.Collapsed -= OnCollapsed;
            DestructionEvents.Creaked -= OnCreaked;
            Generation.BuildingLights.PowerWentOut -= OnPowerWentOut;
            Generation.BackgroundPiece.Broke -= OnBackgroundBroke;
        }

        private void OnPowerWentOut(Vector3 position) => Play(_zap, Random.Range(0.9f, 1.1f), 0.7f);

        private void OnBackgroundBroke(BlockMaterial material, Vector3 position)
        {
            if (Time.time < _nextBackground)
                return;
            _nextBackground = Time.time + BackgroundGap;
            Break(material, BackgroundLoudness);
        }

        private void OnBlockDestroyed(BlockDestroyedInfo info) => Break(info.Material, 1f);

        private void Break(BlockMaterial material, float loudness)
        {
            switch (material)
            {
                case BlockMaterial.Glass:
                    return; // the player's glass-break sound covers it
                case BlockMaterial.Metal:
                case BlockMaterial.Support:
                    Play(_clang, Random.Range(0.85f, 1.15f), 0.8f * loudness);
                    break;
                case BlockMaterial.Wood:
                    Play(_crunches[2], Random.Range(0.9f, 1.2f), 0.7f * loudness);
                    break;
                default:
                    Play(_crunches[Random.Range(0, 2)], Random.Range(0.8f, 1.1f), 0.8f * loudness);
                    break;
            }
        }

        private void OnCreaked(Vector3 position)
        {
            if (_creakVoice.isPlaying)
                return; // several supports going at once creak as one
            _creakVoice.pitch = Random.Range(0.9f, 1.05f);
            _creakVoice.PlayOneShot(_creak, volume);
        }

        private void OnCollapsed(CollapseInfo info)
        {
            // Its own source: re-pitching a shared voice would bend a rumble still playing.
            float size = Mathf.Clamp01(info.Cells.Count / 40f);
            if (_rumbleVoice.isPlaying && size <= _rumbleSize)
                return; // a chain of collapses: the bigger rumble keeps going
            _rumbleSize = size;
            _rumbleVoice.Stop();
            _rumbleVoice.pitch = Mathf.Lerp(1.2f, 0.7f, size);
            _rumbleVoice.PlayOneShot(_rumble, volume * (0.5f + 0.5f * size));
        }

        private void Play(AudioClip clip, float pitch, float loudness)
        {
            if (_frame != Time.frameCount)
            {
                _frame = Time.frameCount;
                _playedThisFrame = 0;
            }
            if (++_playedThisFrame > MaxPerFrame)
                return;
            AudioSource voice = _voices[_next];
            _next = (_next + 1) % _voices.Length;
            voice.pitch = pitch;
            voice.PlayOneShot(clip, volume * loudness);
        }

        private static AudioClip Clip(string name, float[] samples)
        {
            AudioClip clip = AudioClip.Create(name, samples.Length, 1, SynthSound.SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
