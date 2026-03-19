using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ChooseHeroPanel : BasePanel
{
	public Text MoneyText;
	public Text HeroNameText;
	public Text HeroMoneyText;

	public Button LeftBtn;
	public Button RightBtn;
	public Button SureBtn;
	public Button BackBtn;
	public Button BuyHeroBtn;

	private Transform HeroPos;

	public GameObject HeroObj;
	public int NowIndex;
	public RoleInfo NowRoleInfo;

	public override void Init()
	{
		HeroPos = GameObject.Find("HeroPos").transform;

		MoneyText.text = GameDataMgr.Instance.playerData.haveMoney.ToString();

		LeftBtn.onClick.AddListener(() =>
		{
			NowIndex--;
			if (NowIndex < 0)
				NowIndex = GameDataMgr.Instance.roleInfo.Count - 1;
			ChangeHero();
		});

		RightBtn.onClick.AddListener(() =>
		{
			NowIndex++;
			if (NowIndex >= GameDataMgr.Instance.roleInfo.Count)
				NowIndex = 0;
			ChangeHero();
		});

		SureBtn.onClick.AddListener(() =>
		{
			GameDataMgr.Instance.nowSelRole = NowRoleInfo;

			UIManager.Instance.HidePanel<ChooseHeroPanel>();
			UIManager.Instance.ShowPanel<ChooseScenePanel>();
		});

		BackBtn.onClick.AddListener(() =>
		{
			UIManager.Instance.HidePanel<ChooseHeroPanel>();
			Camera.main.GetComponent<CameraAnimator>().TurnRight(() =>
			{
				UIManager.Instance.ShowPanel<BeginPanel>();
			});
		});

		BuyHeroBtn.onClick.AddListener(() =>
		{
			PlayerData data=GameDataMgr.Instance.playerData;
			if (data.haveMoney >= NowRoleInfo.lockMoney)
			{
				data.haveMoney -= NowRoleInfo.lockMoney;
				data.buyHero.Add(NowRoleInfo.id);
				UpdateLockBtn();
				GameDataMgr.Instance.SavePlayerData();
				TipPanel tip = UIManager.Instance.ShowPanel<TipPanel>();
				tip.ChangeTipInfo("购买成功");
			}
			else
			{
				TipPanel tip = UIManager.Instance.ShowPanel<TipPanel>();
				tip.ChangeTipInfo("金钱不足");
			}
		});

		ChangeHero();
	}

	public void ChangeHero()
	{
		if (HeroObj != null)
		{
			Destroy(HeroObj);
			HeroObj = null;
		}

		NowRoleInfo = GameDataMgr.Instance.roleInfo[NowIndex];

		HeroObj = GameObject.Instantiate(Resources.Load<GameObject>(NowRoleInfo.res), HeroPos.position, HeroPos.rotation);

		Destroy(HeroObj.GetComponent<PlayerObject>());

		HeroNameText.text = NowRoleInfo.tips;

		UpdateLockBtn();
	}

	public void UpdateLockBtn()
	{
		if (NowRoleInfo.lockMoney > 0 && !GameDataMgr.Instance.playerData.buyHero.Contains(NowRoleInfo.id))
		{
			BuyHeroBtn.gameObject.SetActive(true);
			HeroMoneyText.text = "￥" + NowRoleInfo.lockMoney;
			SureBtn.gameObject.SetActive(false);
		}
		else
		{
			BuyHeroBtn.gameObject.SetActive(false);
			SureBtn.gameObject.SetActive(true);
		}
	}

	public override void HidePanel(UnityAction callBack = null)
	{
		base.HidePanel(callBack);
		if (HeroObj != null)
		{
			DestroyImmediate(HeroObj);
			HeroObj = null;
		}
	}
}
