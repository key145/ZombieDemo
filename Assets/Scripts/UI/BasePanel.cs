using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public abstract class BasePanel : MonoBehaviour
{
    private CanvasGroup CanvasGroup;

    public float AlphaSpeed=10f;

    private bool isShow=false;

    public UnityAction HideCallBack=null;

    protected virtual void Awake()
    {
        CanvasGroup=this.GetComponent<CanvasGroup>();
        if(CanvasGroup==null)
            CanvasGroup=this.gameObject.AddComponent<CanvasGroup>();
    }

    protected virtual void Start()
    {
        Init();
    }

    public abstract void Init();

    public virtual void ShowPanel()
    {
        CanvasGroup.alpha=0;
        isShow=true;
    }

    public virtual void HidePanel(UnityAction callBack=null)
    {
        CanvasGroup.alpha=1;
        isShow=false;
        HideCallBack=callBack;
    }

    protected virtual void Update()
    {
        if (isShow&&CanvasGroup.alpha!=1)
        {
            CanvasGroup.alpha+=AlphaSpeed*Time.deltaTime;
            if(CanvasGroup.alpha>=1)
                CanvasGroup.alpha=1;
        }
        else if (!isShow && CanvasGroup.alpha != 0)
        {
            CanvasGroup.alpha-=AlphaSpeed*Time.deltaTime;
            if(CanvasGroup.alpha<=0){
                CanvasGroup.alpha=0;
                HideCallBack?.Invoke();
            }
        }
    }
}
