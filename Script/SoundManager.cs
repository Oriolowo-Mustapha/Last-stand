using Godot;
using System;

public partial class SoundManager : Node
{
    public static SoundManager Instance { get; private set; }

    private AudioStreamPlayer _shootPlayer;
    private AudioStreamPlayer _enemyDeathPlayer;
    private AudioStreamPlayer _bgMusicPlayer;

    public override void _Ready()
    {
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;

        _shootPlayer = CreatePlayer(-5f);
        _enemyDeathPlayer = CreatePlayer(-5f);
        _bgMusicPlayer = CreatePlayer(-12f);

        _shootPlayer.Stream = GenerateShootSound();
        _enemyDeathPlayer.Stream = GenerateDeathSound();
        _bgMusicPlayer.Stream = GenerateBgMusic();

        // Start background music
        _bgMusicPlayer.Finished += () => _bgMusicPlayer.Play();
        _bgMusicPlayer.Play();
    }

    private AudioStreamPlayer CreatePlayer(float volumeDb)
    {
        var player = new AudioStreamPlayer();
        player.VolumeDb = volumeDb;
        AddChild(player);
        return player;
    }

    public void PlayShoot()
    {
        _shootPlayer.Play();
    }

    public void PlayEnemyDeath()
    {
        _enemyDeathPlayer.Play();
    }

    public void StopMusic()
    {
        _bgMusicPlayer.Stop();
    }

    // Short punchy shoot sound
    private AudioStreamWav GenerateShootSound()
    {
        int sampleRate = 22050;
        float duration = 0.1f;
        int numSamples = (int)(sampleRate * duration);
        byte[] data = new byte[numSamples * 2]; // 16-bit

        for (int i = 0; i < numSamples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = 1f - (t / duration); // decay
            float freq = 800f - (t * 4000f); // pitch drops
            float sample = Mathf.Sin(t * freq * Mathf.Tau) * envelope * 0.5f;
            // Add noise
            sample += (GD.Randf() - 0.5f) * envelope * 0.3f;

            short val = (short)(sample * 32000);
            data[i * 2] = (byte)(val & 0xFF);
            data[i * 2 + 1] = (byte)((val >> 8) & 0xFF);
        }

        var stream = new AudioStreamWav();
        stream.Format = AudioStreamWav.FormatEnum.Format16Bits;
        stream.MixRate = sampleRate;
        stream.Stereo = false;
        stream.Data = data;
        return stream;
    }

    // Explosion-like death sound
    private AudioStreamWav GenerateDeathSound()
    {
        int sampleRate = 22050;
        float duration = 0.3f;
        int numSamples = (int)(sampleRate * duration);
        byte[] data = new byte[numSamples * 2];

        for (int i = 0; i < numSamples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = 1f - (t / duration);
            envelope *= envelope;
            float sample = Mathf.Sin(t * 200f * Mathf.Tau) * envelope * 0.3f;
            sample += Mathf.Sin(t * 80f * Mathf.Tau) * envelope * 0.3f;
            sample += (GD.Randf() - 0.5f) * envelope * 0.4f;

            short val = (short)(sample * 32000);
            data[i * 2] = (byte)(val & 0xFF);
            data[i * 2 + 1] = (byte)((val >> 8) & 0xFF);
        }

        var stream = new AudioStreamWav();
        stream.Format = AudioStreamWav.FormatEnum.Format16Bits;
        stream.MixRate = sampleRate;
        stream.Stereo = false;
        stream.Data = data;
        return stream;
    }

    // Simple looping background beat
    private AudioStreamWav GenerateBgMusic()
    {
        int sampleRate = 22050;
        float duration = 4.0f; // 4 second loop
        int numSamples = (int)(sampleRate * duration);
        byte[] data = new byte[numSamples * 2];

        float bpm = 120f;
        float beatDuration = 60f / bpm;

        for (int i = 0; i < numSamples; i++)
        {
            float t = (float)i / sampleRate;
            float beatPos = t % beatDuration;
            float sample = 0f;

            // Bass drum on every beat
            if (beatPos < 0.1f)
            {
                float env = 1f - (beatPos / 0.1f);
                env *= env;
                float freq = 60f + (1f - beatPos / 0.1f) * 80f;
                sample += Mathf.Sin(beatPos * freq * Mathf.Tau) * env * 0.4f;
            }

            // Hi-hat on off-beats
            float halfBeat = beatDuration / 2f;
            float offBeatPos = (t + halfBeat) % beatDuration;
            if (offBeatPos < 0.03f)
            {
                float env = 1f - (offBeatPos / 0.03f);
                sample += (GD.Randf() - 0.5f) * env * 0.15f;
            }

            // Subtle bass line
            int beatNum = (int)(t / beatDuration) % 4;
            float[] bassNotes = { 55f, 55f, 73.4f, 65.4f };
            sample += Mathf.Sin(t * bassNotes[beatNum] * Mathf.Tau) * 0.1f;

            short val = (short)(Mathf.Clamp(sample, -1f, 1f) * 32000);
            data[i * 2] = (byte)(val & 0xFF);
            data[i * 2 + 1] = (byte)((val >> 8) & 0xFF);
        }

        var stream = new AudioStreamWav();
        stream.Format = AudioStreamWav.FormatEnum.Format16Bits;
        stream.MixRate = sampleRate;
        stream.Stereo = false;
        stream.LoopMode = AudioStreamWav.LoopModeEnum.Forward;
        stream.LoopBegin = 0;
        stream.LoopEnd = numSamples;
        stream.Data = data;
        return stream;
    }
}
