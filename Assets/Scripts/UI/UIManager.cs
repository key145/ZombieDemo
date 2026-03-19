using System.Collections.Generic;
using UnityEngine;

public class UIManager
{
    private UIManager(){
        GameObject canvas=GameObject.Instantiate(Resources.Load<GameObject>("UI/Canvas"));
        Canvas=canvas.transform;
        GameObject.DontDestroyOnLoad(canvas);
    }

    private static UIManager instance=new UIManager();

    public static UIManager Instance=>instance;

    public Transform Canvas;

    private Dictionary<string,BasePanel> PanelDic=new Dictionary<string, BasePanel>();

    public T ShowPanel<T>()where T:BasePanel
    {
        string name=typeof(T).Name;

        if(PanelDic.ContainsKey(name))
            return PanelDic[name] as T;

        GameObject panelobj=GameObject.Instantiate(Resources.Load<GameObject>("UI/"+name));
        panelobj.transform.SetParent(Canvas,false);
        T panel=panelobj.GetComponent<T>();
        panel.ShowPanel();
        PanelDic.Add(name,panel);
        return panel;
    }

    public void HidePanel<T>(bool isFade=true)where T : BasePanel
    {
        string name=typeof(T).Name;
        if (PanelDic.ContainsKey(name))
        {
            if (isFade)
            {
                PanelDic[name].HidePanel(() =>
                {
                    GameObject.Destroy(PanelDic[name].gameObject);
                    PanelDic.Remove(name);
                });
            }
            else
            {
                GameObject.Destroy(PanelDic[name].gameObject);
                PanelDic.Remove(name);
            }
        }
    }

    public T GetPanel<T>()where T : BasePanel
    {
        string name=typeof(T).Name;
        if (PanelDic.ContainsKey(name))
        {
            return PanelDic[name] as T;
        }
        return null;
    }
}
