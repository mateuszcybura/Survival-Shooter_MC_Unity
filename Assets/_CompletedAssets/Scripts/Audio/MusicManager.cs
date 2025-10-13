using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;

    [Header("FMOD Event")]
    [EventRef]
    public string music;
    [EventRef]
    public string ambience;

    [Header("FMOD Snapshot")]
    [EventRef]
    public string pauseSnapshot;

    public EventInstance fmodEventMusic;
    public EventInstance fmodEventAmbience;
    public EventInstance fmodPauseSnapshot;

    Bus sfxBus;

    public VCA musicVCA;
    public VCA sfxVCA;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            sfxBus = RuntimeManager.GetBus("bus:/SFX");

            musicVCA = RuntimeManager.GetVCA("vca:/Music");
            sfxVCA = RuntimeManager.GetVCA("vca:/SFX");

            fmodPauseSnapshot = RuntimeManager.CreateInstance(pauseSnapshot);

            fmodEventMusic = RuntimeManager.CreateInstance(music);
            fmodEventAmbience = RuntimeManager.CreateInstance(ambience);
            fmodEventMusic.start();
            fmodEventAmbience.start();
        }
        else
        {
            Destroy(gameObject); // Prevent duplicates if scene reloads
        }
    }

    public void PauseFMODEvents()
    {
        sfxBus.setPaused(true);
        fmodPauseSnapshot.start();
    }
    public void UnPauseFMODEvents()
    {
        sfxBus.setPaused(false);
        fmodPauseSnapshot.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnDestroy()
    {
        fmodEventMusic.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        fmodEventMusic.release();

        fmodEventAmbience.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        fmodEventAmbience.release();

        fmodPauseSnapshot.release();
    }
}
