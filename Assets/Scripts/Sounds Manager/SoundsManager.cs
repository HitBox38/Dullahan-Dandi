using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundsManager : MonoBehaviour
{
    [SerializeField] private Sound[] sounds;
    private GameObject soundObject;

    private bool didHit = false;
    private float volume = 0.7f;

    private void Start()
    {
        InitializeSounds();
    }

    private void InitializeSounds()
    {
        soundObject = Camera.main.transform.GetChild(0).gameObject;
        foreach (Sound s in sounds)
        {
            if(s.single) continue;
            s.source = soundObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
        }
    }

    private void OnEnable()
    {
        PlayerMovement.OnPlayerDash += PlayDashSound;
        PlayerAttack.OnEnemyHit += HitSound;
        PlayerAttack.OnPlayerLightAttack += LightAttackSounds;
        PlayerAttack.OnPlayerHeavyAttack += HeavyAttackSound;
        SceneController.OnSceneMove += SceneMoved;
        GameSettings.OnGameSettingsChange += SettingChanged;
        HeadAbilityBase.OnHeadSound += PlayHeadSound;
        Room.OnPlayerRoomComplete += PlayRoomComplete;
        Room.OnRoomSpawnEnemy += PlayEnemySound;
        RunesPortal.OnPlayerEnterPortal += PlayPortalSound;
    }

    private void OnDisable()
    {
        PlayerMovement.OnPlayerDash -= PlayDashSound;
        PlayerAttack.OnEnemyHit -= HitSound;
        PlayerAttack.OnPlayerLightAttack -= LightAttackSounds;
        PlayerAttack.OnPlayerHeavyAttack -= HeavyAttackSound;
        SceneController.OnSceneMove -= SceneMoved;
        GameSettings.OnGameSettingsChange -= SettingChanged;
        HeadAbilityBase.OnHeadSound -= PlayHeadSound;
        Room.OnPlayerRoomComplete -= PlayRoomComplete;
        Room.OnRoomSpawnEnemy -= PlayEnemySound;
        RunesPortal.OnPlayerEnterPortal -= PlayPortalSound;
    }

    private void SettingChanged(PlayerSettings settings)
    {
        if (volume != settings.masterVolume)
        {
            volume = settings.masterVolume;
            ChangeMasterVolume(volume);
        }
    }

    private void SceneMoved(int _)
    {
        InitializeSounds();
    }

    private void PlayDashSound(float _)
    {
        Play("Dash");
    }

    private void HitSound(Enemy _, float __, Vector3 ___, Transform ____)
    {
        //Play("AttackHit");
        didHit = true;
    }

    private void PlayHeadSound(string str)
    {
        Play(str);
    }

    private void ChangeMasterVolume(float vol)
    {
        foreach (Sound s in sounds)
        {
            s.source.volume = vol * s.volume;
        }
    }

    private void PlayRoomComplete()
    {
        Play("RoomComplete");
    }

    private void PlayPortalSound(BountySO _)
    {
        Play("PortalEnter");
    }

    private void PlayEnemySound()
    {
        Play("EnemySpawn");
    }

    private void LightAttackSounds(int attackType)
    {
        StartCoroutine(WaitForHitLightAttackSound(attackType));
    }

    private void HeavyAttackSound()
    {
        StartCoroutine(WaitForHitHeavyAttackSound());
    }

    private IEnumerator WaitForHitLightAttackSound(int attackType)
    {
        yield return new WaitForEndOfFrame();
        if (didHit)
        {
            if (attackType == 1) Play("Attack1Hit");
            else if (attackType == 2) Play("Attack2Hit");
            else if (attackType == 3) Play("Attack3Hit");
            didHit = false;
        }
        else
        {
            if (attackType == 1) Play("Attack1");
            else if (attackType == 2) Play("Attack2");
            else if (attackType == 3) Play("Attack3");
        }
    }

    private IEnumerator WaitForHitHeavyAttackSound()
    {
        yield return new WaitForEndOfFrame();
        if (didHit) 
        {
            Play("Attack3Hit");
            didHit = false;
        }
        else Play("Attack3");
    }

    private void Play(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
        {
            Debug.Log($"Sound '{name}' doesnt exist");
            return;
        }
        if(s.single)
        {
            GameObject tempSoundObj = new("tempSound", typeof(AudioSource));
            s.source = tempSoundObj.GetComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
            s.source.Play();
            StartCoroutine(DeleteSoundAtEnd(s, tempSoundObj));
        }
        else
        {
            s.source.Play();
        }
    }

    private IEnumerator DeleteSoundAtEnd(Sound sound, GameObject sourceObj)
    {
        yield return new WaitForSeconds(sound.clip.length + .25f);
        Destroy(sourceObj);
    }
}

[System.Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;
    [Range(0f, 1f)]
    public float volume = 0.7f;
    [Range(0f, 1f)]
    public float pitch = 1f;
    public bool loop = false;
    public bool single = false;

    [HideInInspector]
    public AudioSource source;
}
