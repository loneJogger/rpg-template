using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;

namespace RpgEngine.Audio;

public class AudioManager
{
    public const float VolumeSfxLoud  = 0.9f;
    public const float VolumeSfxSoft  = 0.8f;
    public const float VolumeBgmTitle = 0.7f;
    public const float VolumeBgmWorld = 0.5f;
    public const float VolumeBgmInterior = 0.25f;

    private Song? _currentMusic;

    public float MusicVolume
    {
        get => MediaPlayer.Volume;
        set => MediaPlayer.Volume = value;
    }

    public void PlayMusic(Song song, bool loop = true)
    {
        if (_currentMusic == song) return;
        _currentMusic = song;
        MediaPlayer.IsRepeating = loop;
        MediaPlayer.Play(song);
    }

    public void StopMusic() => MediaPlayer.Stop();
    public void PauseMusic() => MediaPlayer.Pause();
    public void ResumeMusic() => MediaPlayer.Resume();

    public void PlaySound(SoundEffect sound, float volume = 1f, float pitch = 0f, float pan = 0f)
    {
        sound.Play(volume, pitch, pan);
    }
}
