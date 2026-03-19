using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GamePanel : BasePanel
{
	public Slider HpSlider;

	public Text HpText;
	public Text WaveText;
	public Text MoneyText;

	public Button QuitBtn;

	public List<Tower>TowerList=new List<Tower>();

	public Transform TowerParent;

	//当前进入和选中的造塔点 
	private TowerPoint nowSelTowerPoint;

	//用来标识  是否检测 造塔输入的
	private bool checkInput;

	public override void Init()
	{
		QuitBtn.onClick.AddListener(() =>
		{
			UIManager.Instance.HidePanel<GamePanel>();
			SceneManager.LoadScene("BeginScene");
		});

		TowerParent.gameObject.SetActive(false);
	}

	public void UpdateHp(int hp,int maxHp)
	{
		HpText.text = $"{hp}/{maxHp}";
		HpSlider.value = (float)hp / (float)maxHp;
	}

	public void UpdateMoney(int money)
	{
		MoneyText.text = money.ToString();
	}

	public void UpdateWave(int wave,int maxWave)
	{
		WaveText.text = wave.ToString()+ "/" + maxWave.ToString();
	}

	/// <summary>
	/// 更新当前选中造塔点 界面的一些变化
	/// </summary>
	public void UpdateSelTower(TowerPoint point)
	{
		//根据造塔点的信息 决定 界面上的显示内容
		nowSelTowerPoint = point;

		//如果传入数据是空
		if (nowSelTowerPoint == null)
		{
			checkInput = false;
			//隐藏下方造塔按钮
			TowerParent.gameObject.SetActive(false);
		}
		else
		{
			checkInput = true;
			//显示下方造塔按钮
			TowerParent.gameObject.SetActive(true);

			//如果没有造过塔
			if (nowSelTowerPoint.nowTowerInfo == null)
			{
				for (int i = 0; i < TowerList.Count; i++)
				{
					TowerList[i].gameObject.SetActive(true);
					TowerList[i].InitInfo(nowSelTowerPoint.chooseIDs[i], "数字键" + (i + 1));
				}
			}
			//如果造过塔
			else
			{
				for (int i = 0; i < TowerList.Count; i++)
				{
					TowerList[i].gameObject.SetActive(false);
				}
				TowerList[1].gameObject.SetActive(true);
				TowerList[1].InitInfo(nowSelTowerPoint.nowTowerInfo.nextLev, "空格键");
			}
		}

	}


	protected override void Update()
	{
		base.Update();
		//主要用于造塔点 键盘输入 造塔
		if (!checkInput)
			return;

		//如果没有造过塔 那么久检测1 2 3 按钮去建造塔
		if (nowSelTowerPoint.nowTowerInfo == null)
		{
			if (Input.GetKeyDown(KeyCode.Alpha1))
			{
				nowSelTowerPoint.CreateTower(nowSelTowerPoint.chooseIDs[0]);
			}
			else if (Input.GetKeyDown(KeyCode.Alpha2))
			{
				nowSelTowerPoint.CreateTower(nowSelTowerPoint.chooseIDs[1]);
			}
			else if (Input.GetKeyDown(KeyCode.Alpha3))
			{
				nowSelTowerPoint.CreateTower(nowSelTowerPoint.chooseIDs[2]);
			}
		}
		//造过塔 就检测空格键 去建造
		else
		{
			if (Input.GetKeyDown(KeyCode.Space))
			{
				nowSelTowerPoint.CreateTower(nowSelTowerPoint.nowTowerInfo.nextLev);
			}
		}
	}
}
