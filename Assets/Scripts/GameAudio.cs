using UnityEngine;

// Sesleri tek bir kaynaktan calar. Para nesnesi silinse veya sahne degisse de
// baslamis ses yarida kesilmez. Inspector'a elle dosya baglamak gerekmez.
[DisallowMultipleComponent]
public sealed class GameAudio : MonoBehaviour
{
    private static GameAudio instance;
    private AudioSource source;
    private AudioClip jump;
    private AudioClip coin;
    private AudioClip hit;
    private AudioClip gameOver;
    private AudioClip click;

    public static GameAudio Instance
    {
        get
        {
            if (instance == null)
                instance = FindFirstObjectByType<GameAudio>();
            if (instance == null)
                instance = new GameObject("GameAudio").AddComponent<GameAudio>();
            return instance;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticReference()
    {
        instance = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitializeAudio()
    {
        // Ana menu veya oyun sahnesi dogrudan acilabilir.
        _ = Instance;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        source.volume = 0.7f;
        source.ignoreListenerPause = true;

        jump = LoadClip("Jump");
        coin = LoadClip("Coin");
        hit = LoadClip("Hit");
        gameOver = LoadClip("GameOver");
        click = LoadClip("Click");
    }

    private static AudioClip LoadClip(string clipName)
    {
        AudioClip clip = Resources.Load<AudioClip>("GameAudio/" + clipName);
        if (clip == null)
            Debug.LogWarning("Ses dosyasi bulunamadi: Assets/Resources/GameAudio/" + clipName + ".wav");
        return clip;
    }

    private void Play(AudioClip clip)
    {
        if (source != null && clip != null)
            source.PlayOneShot(clip);
    }

    public void PlayJump() { Play(jump); }
    public void PlayCoin() { Play(coin); }
    public void PlayHit() { Play(hit); }
    public void PlayGameOver() { Play(gameOver); }
    public void PlayClick() { Play(click); }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }
}
