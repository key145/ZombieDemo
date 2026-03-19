using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class BackMusic : MonoBehaviour
{
    private static BackMusic instance;

    public static BackMusic Instance=>instance;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(this);

        audioSource = GetComponent<AudioSource>();

        SetIsOpen(GameDataMgr.Instance.musicData.musicOpen);
        ChangeValue(GameDataMgr.Instance.musicData.musicValue);
    }

    private AudioSource audioSource;

    public void SetIsOpen(bool isOpen)
    {
        audioSource.mute=!isOpen;
    }

    public void ChangeValue(float val)
    {
        audioSource.volume=val;
    }
}
