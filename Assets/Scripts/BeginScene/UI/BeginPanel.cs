using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BeginPanel : BasePanel
{
    public Button StartBtn;
    public Button SettingBtn;
    public Button AboutBtn;
    public Button QuitBtn;

    public override void Init()
    {
        StartBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<BeginPanel>();
            Camera.main.GetComponent<CameraAnimator>().TurnLeft(() =>
            {
                UIManager.Instance.ShowPanel<ChooseHeroPanel>();
            });
        });

        SettingBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.ShowPanel<SettingPanel>();
        });

        AboutBtn.onClick.AddListener(() =>
        {
            
        });

        QuitBtn.onClick.AddListener(() =>
        {
            Debug.Log("退出游戏");
            Application.Quit();
        });
    }


}
