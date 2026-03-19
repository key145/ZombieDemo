using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TipPanel : BasePanel
{
	public Button SureBtn;

	public Text TipInfoText;

	public override void Init()
	{
		SureBtn.onClick.AddListener(() =>
		{
			UIManager.Instance.HidePanel<TipPanel>();
		});
	}

	public void ChangeTipInfo(string info)
	{
		TipInfoText.text = info;
	}
}
