using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class MainTowerObject : MonoBehaviour
{
	private static MainTowerObject instance;

	public static MainTowerObject Instance => instance;

	private int Hp;
	private int MaxHp;

	private bool isDead;

	private void Awake()
	{
		if(instance == null)
			instance = this;
		else
		{
			Destroy(this);
		}
	}

	public void UpdateHp(int hp,int maxHp)
	{
		Hp = hp;
		MaxHp = maxHp;

		UIManager.Instance.GetPanel<GamePanel>().UpdateHp(Hp, MaxHp);
	}

	public void Wound(int dmg)
	{
		if (isDead) return;
		Hp -= dmg;

		if (Hp <= 0)
		{
			Hp = 0;
			isDead = true;
			OverPanel panel=UIManager.Instance.ShowPanel<OverPanel>();
			panel.InitInfo(GameLevelMgr.Instance.player.Money / 2, false);
		}

		UpdateHp(Hp, MaxHp);
	}

	private void OnDestroy()
	{
		instance = null;
	}
}
