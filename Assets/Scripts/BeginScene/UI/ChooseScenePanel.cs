using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChooseScenePanel : BasePanel
{
	public Button LeftBtn;
	public Button RightBtn;
	public Button SureBtn;
	public Button BackBtn;

	public Text SceneTipText;

	public Image SceneIconImage;

	private int NowIndex = 0;
	private SceneInfo NowSceneInfo;

	public override void Init()
	{
		LeftBtn.onClick.AddListener(() =>
		{
			NowIndex--;
			if (NowIndex < 0)
				NowIndex = GameDataMgr.Instance.sceneInfo.Count - 1;
			ChangeSceneInfo();
		});

		RightBtn.onClick.AddListener(() =>
		{
			NowIndex++;
			if (NowIndex >= GameDataMgr.Instance.sceneInfo.Count)
				NowIndex = 0;
			ChangeSceneInfo();
		});

		BackBtn.onClick.AddListener(() =>
		{
			UIManager.Instance.HidePanel<ChooseScenePanel>();
			UIManager.Instance.ShowPanel<ChooseHeroPanel>();
		});

		SureBtn.onClick.AddListener(() =>
		{
			GameDataMgr.Instance.nowSelScene = NowSceneInfo;
			UIManager.Instance.HidePanel<ChooseScenePanel>();
			AsyncOperation ao = SceneManager.LoadSceneAsync(NowSceneInfo.sceneName);
			ao.completed += (obj) =>
			{
				GameLevelMgr.Instance.InitInfo(NowSceneInfo);
				Cursor.lockState = CursorLockMode.Locked;
			};
		});

		ChangeSceneInfo();
	}

	public void ChangeSceneInfo()
	{
		NowSceneInfo = GameDataMgr.Instance.sceneInfo[NowIndex];
		SceneTipText.text = "√˚≥∆:\n" + NowSceneInfo.name + "\n√Ë ˆ:\n" + NowSceneInfo.tips;
		SceneIconImage.sprite = Resources.Load<Sprite>(NowSceneInfo.imgRes);
	}
}
