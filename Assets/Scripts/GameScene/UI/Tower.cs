using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tower : MonoBehaviour
{
	public Image TowerIcon;

	public Text TowerMoneyText;

	public Text TipsText;

	//初始化按钮
	public void InitInfo(int id,string inputStr)
	{
		TowerInfo towerInfo = GameDataMgr.Instance.towerInfo[id - 1];
		TowerIcon.sprite = Resources.Load<Sprite>(towerInfo.imgRes);
		TowerMoneyText.text = "￥" + towerInfo.money;
		TipsText.text = inputStr;

		if (towerInfo.money > GameLevelMgr.Instance.player.Money)
			TowerMoneyText.text = "资金不足";
	}
}
