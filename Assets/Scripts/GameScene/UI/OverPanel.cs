using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OverPanel : BasePanel
{
	public Text WinText;
	public Text TipText;
	public Text MoneyText;

	public Button SureBtn;

	public override void Init()
	{
		SureBtn.onClick.AddListener(() =>
		{
			UIManager.Instance.HidePanel<GamePanel>();
			UIManager.Instance.HidePanel<OverPanel>();

			GameLevelMgr.Instance.Clear();

			SceneManager.LoadScene("BeginScene");
		});
	}

	public void InitInfo(int money,bool isWin)
	{
		WinText.text = isWin ? "Ê¤Àû" : "Ê§°Ü";
		TipText.text = isWin ? "ÓÎÏ·Ê¤Àû½±Àø" : "ÓÎÏ·Ê§°Ü½±Àø";
		MoneyText.text = "£¤" + money;

		GameDataMgr.Instance.playerData.haveMoney += money;
		GameDataMgr.Instance.SavePlayerData();
	}

	public override void ShowPanel()
	{
		base.ShowPanel();
		Cursor.lockState = CursorLockMode.None;
	}
}
