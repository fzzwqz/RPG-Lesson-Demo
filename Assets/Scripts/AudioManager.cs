using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [SerializeField] private AudioDataBaseSO audioDatabase;
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;
    [Space]
    private AudioClip lastMusicPlayed;
    private Transform player;           //音效是播给玩家听的

    private string currentBgmGroupName;
    private Coroutine currentBgmCo;
    [SerializeField] private bool bgmShouldPlay;

    private void Awake()
    {
        if(instance!=null&&instance!=this)
        {
            Destroy(gameObject);
            return;
        }
        instance=this;
        DontDestroyOnLoad(gameObject); 
    }
    private void Update()
    {
        if (bgmSource.isPlaying == false && bgmShouldPlay)
        {
            if(string.IsNullOrEmpty(currentBgmGroupName))
                NextBGM(currentBgmGroupName);
        }
        if (bgmSource.isPlaying && bgmShouldPlay == false)
            StopBGM();
    }
    public void StartBGM(string musicGroup)
    {
        bgmShouldPlay=true;
        if (musicGroup == currentBgmGroupName)
            return;
        NextBGM(musicGroup);
    }
    public void NextBGM(string musicGroup)
    {
        bgmShouldPlay = true;
        currentBgmGroupName = musicGroup;
        if(currentBgmCo!=null)
            StopCoroutine(currentBgmCo);
       currentBgmCo= StartCoroutine(SwitchMusicCo(musicGroup));
    }
    public void StopBGM()
    {
        bgmShouldPlay = false;
        StartCoroutine(FadeVolumeCo(bgmSource, 0, 1));
        if(currentBgmCo!=null)
            StopCoroutine(currentBgmCo);
    }
    private IEnumerator SwitchMusicCo(string musicGroup)
    {
        AudioClipData data = audioDatabase.Get(musicGroup);         //同一组的不同音乐，或者是不同组的音乐切换
        AudioClip nextMusic=data.GetRandomClip();

        if(data==null||data.clips.Count==0)
        {
            Debug.Log("No audio found for group" + musicGroup);
            yield break;
        }
        if(data.clips.Count>1)
        {
            while (nextMusic == lastMusicPlayed)
                nextMusic = data.GetRandomClip();
        }
        if (bgmSource.isPlaying)
            yield return FadeVolumeCo(bgmSource, 0, 1f);
        lastMusicPlayed = nextMusic;
        bgmSource.clip = nextMusic;
        bgmSource.volume = 0;
        bgmSource.Play();

        StartCoroutine(FadeVolumeCo(bgmSource, data.maxVolume, 1f));
    }
    private IEnumerator FadeVolumeCo(AudioSource source,float targetVolume,float duration)
    {
        float time = 0;
        float startVolume=source.volume;
        while(time<duration)
        {
            time += Time.deltaTime;
            source.volume = Mathf.Lerp(startVolume, targetVolume, time / duration);
            yield return null;  
        }
        source.volume = targetVolume;
    }
    public void PlaySFX(string soundName, AudioSource sfxSource,float minDistanceToHearSound=5)
    {
        if (player == null)
            player = Player.Instance.transform;
        var data = audioDatabase.Get(soundName);
        if (data == null)
        {
            Debug.Log("播放" + soundName+"为空");
            return;
        }
        var clip = data.GetRandomClip();        //找到了目前
        if (clip == null) return;

        float maxVolume = data.maxVolume;
        float distance = Vector2.Distance(sfxSource.transform.position, player.position);
        float t = Mathf.Clamp01(1 - (distance / minDistanceToHearSound));
        sfxSource.pitch = Random.Range(.95f, 1.1f);
        sfxSource.volume = Mathf.Lerp(0, maxVolume, t*t);
        sfxSource.PlayOneShot(clip);
    }

    public void PlayGlobalSFX(string soundName)
    {
        var data=audioDatabase.Get(soundName);
        if (data == null) return;
        var clip = data.GetRandomClip();
        if (clip == null) return;

        Debug.Log("播放了" + soundName);
        sfxSource.pitch = Random.Range(.95f, 1.1f);
        sfxSource.volume=data.maxVolume;
        sfxSource.PlayOneShot(clip);
        
    }
}
