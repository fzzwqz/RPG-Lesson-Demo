using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using UnityEngine;

[CreateAssetMenu(menuName = "Audio/Audio Database")]
public class AudioDataBaseSO : ScriptableObject
{
    public List<AudioClipData> player;          //player的各种行为音效
    public List<AudioClipData> uiAudio;

    [Header("Music Lists")]
    public List<AudioClipData> mainMenuMusic;
    public List<AudioClipData> levelMusic;

    private Dictionary<string, AudioClipData> clipCollection = new Dictionary<string, AudioClipData>();

    private void OnEnable()
    {
        clipCollection = new Dictionary<string, AudioClipData>();
        AddToCollection(player);
        AddToCollection(uiAudio);
        AddToCollection(mainMenuMusic);
        AddToCollection(levelMusic);
    }
    private void AddToCollection(List<AudioClipData> toAdd)
    {
        foreach (AudioClipData clip in toAdd)
        {
            if (clip != null && clipCollection.ContainsKey(clip.audioName) == false)
            {
                clipCollection.Add(clip.audioName, clip);
            }
        }
    }

    public AudioClipData Get(string groupName)
    {
        return clipCollection.TryGetValue(groupName, out var data) ? data : null;
    }
}

[System.Serializable]
public class AudioClipData
{
    public string audioName;
    public List<AudioClip> clips = new List<AudioClip>();       //clips放同一行为的不同音效
    [Range(0f, 1f)] public float maxVolume = 1f;

    public AudioClip GetRandomClip()
    {
        if (clips == null || clips.Count == 0)
            return null;
        return clips[Random.Range(0, clips.Count)];
    }
   }
