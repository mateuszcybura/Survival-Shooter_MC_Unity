using UnityEngine;
using System.Collections;
using UnityEngine.Audio;

public class MixLevels : MonoBehaviour {

	public AudioMixer masterMixer;

	public void SetSfxLvl(float sfxLvl)
	{
		//masterMixer.SetFloat("sfxVol", sfxLvl);
		MusicManager.instance.sfxVCA.setVolume(sfxLvl);
	}

	public void SetMusicLvl (float musicLvl)
	{
		//masterMixer.SetFloat ("musicVol", musicLvl);
		MusicManager.instance.musicVCA.setVolume(musicLvl);
	}
}
