using UnityEngine;
using UnityEngine.Audio;
using Zenject;

public class AudioService : MonoBehaviour, IAudioService
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioLibrary library; 

    [Inject]
    public void Construct()
    {
        library.Initialize();
    }
    public void PlaySound(SoundType soundName)
    {
        var clip = library.GetClip(soundName, out float vol);
        
        if (clip != null 
            && soundName != SoundType.Background_Menu
            && soundName != SoundType.Background_Game)
        {
            musicSource.PlayOneShot(clip, vol);
        }
        else if (clip != null && musicSource.clip != clip)
        {
            musicSource.clip = clip;
            musicSource.volume = vol;
            musicSource.Play();
        }
    }

    public void SetSoundVolume(float volume)
    {
        var db = Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20;
        mixer.SetFloat("MasterVolume", db);
    }
}