using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : BasePanel
{
    public Button ExitBtn;

    public Slider SliderSound;
    public Slider SliderMusic;

    public Toggle TogSound;
    public Toggle TogMusic;

    public override void Init()
    {
        MusicData data = GameDataMgr.Instance.musicData;
		SliderMusic.value = data.musicValue;
		SliderSound.value = data.soundValue;
		TogMusic.isOn = data.musicOpen;
		TogSound.isOn = data.soundOpen;

		ExitBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<SettingPanel>();
            GameDataMgr.Instance.SaveMusicData();
        });

        SliderMusic.onValueChanged.AddListener((val) =>
        {
            GameDataMgr.Instance.musicData.musicValue = val;
            BackMusic.Instance.ChangeValue(val);
        });

        SliderSound.onValueChanged.AddListener((val) =>
        {
			GameDataMgr.Instance.musicData.soundValue = val;
		});

        TogSound.onValueChanged.AddListener((val) =>
        {
			GameDataMgr.Instance.musicData.soundOpen = val;
		});

        TogMusic.onValueChanged.AddListener((val) =>
        {
			GameDataMgr.Instance.musicData.musicOpen = val;
			BackMusic.Instance.SetIsOpen(val);
		});
    }

	public override void ShowPanel()
	{
		base.ShowPanel();
	}
}
