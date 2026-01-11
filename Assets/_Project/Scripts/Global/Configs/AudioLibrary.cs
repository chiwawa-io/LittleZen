using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Configs/AudioLibrary")]
public class AudioLibrary : ScriptableObject
{
    [System.Serializable]
    public struct SoundEntry
    {
        public SoundType Type;
        public AudioClip Clip;
        [Range(0f, 1f)] public float Volume;
    }

    public List<SoundEntry> Sounds;

    private Dictionary<SoundType, SoundEntry> _lookup;

    public void Initialize()
    {
        _lookup = new Dictionary<SoundType, SoundEntry>();
        foreach (var s in Sounds)
        {
            if (!_lookup.ContainsKey(s.Type)) _lookup.Add(s.Type, s);
        }
    }

    public AudioClip GetClip(SoundType type, out float volume)
    {
        if (_lookup == null) Initialize();

        if (_lookup.TryGetValue(type, out var entry))
        {
            volume = entry.Volume;
            return entry.Clip;
        }
        
        volume = 1f;
        return null;
    }
}