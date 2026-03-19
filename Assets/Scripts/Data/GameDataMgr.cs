using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class GameDataMgr
{
    private static GameDataMgr instance=new GameDataMgr();

    public static GameDataMgr Instance=>instance;

    public RoleInfo nowSelRole;

    public SceneInfo nowSelScene;

    public MusicData musicData;

    public List<RoleInfo> roleInfo=new List<RoleInfo>();

    public List<SceneInfo> sceneInfo=new List<SceneInfo>();

    public List<MonsterInfo> monsterInfo = new List<MonsterInfo>();

    public List<TowerInfo>towerInfo=new List<TowerInfo>();

    public PlayerData playerData;

    private GameDataMgr()
    {
        musicData=JsonMgr.Instance.LoadData<MusicData>("MusicData");

        roleInfo = JsonMgr.Instance.LoadData<List<RoleInfo>>("RoleInfo");

        sceneInfo = JsonMgr.Instance.LoadData<List<SceneInfo>>("SceneInfo");

        monsterInfo = JsonMgr.Instance.LoadData<List<MonsterInfo>>("MonsterInfo");

        towerInfo = JsonMgr.Instance.LoadData<List<TowerInfo>>("TowerInfo");

		playerData = JsonMgr.Instance.LoadData<PlayerData>("PlayerData");
	}

    /// <summary>
    /// 存储MusicData到Json中
    /// </summary>
    public void SaveMusicData()
    {
        JsonMgr.Instance.SaveData(musicData,"MusicData");
    }

	/// <summary>
	/// 存储PlayerData到Json中
	/// </summary>
	public void SavePlayerData()
    {
        JsonMgr.Instance.SaveData(playerData, "PlayerData");
    }

    /// <summary>
    /// 播放音效
    /// </summary>
    /// <param name="res">音效地址</param>
    public void PlaySound(string res)
    {
        GameObject SoundPlayer = new GameObject();
        AudioSource audioSource = SoundPlayer.AddComponent<AudioSource>();
        audioSource.clip = Resources.Load<AudioClip>(res);
        audioSource.volume = musicData.soundValue;
        audioSource.mute = !musicData.soundOpen;
        audioSource.Play();

        GameObject.Destroy(SoundPlayer, 1);
	}
}
