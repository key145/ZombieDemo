using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CameraAnimator : MonoBehaviour
{
    public UnityAction overAction;

    private Animator cameraAnimator;

    void Start()
    {
        cameraAnimator=Camera.main.GetComponent<Animator>();
    }

    public void TurnLeft(UnityAction action)
    {
        cameraAnimator.SetTrigger("TurnLeft");
		overAction = action;
	}

    public void TurnRight(UnityAction action)
    {
        cameraAnimator.SetTrigger("TurnRight");
		overAction = action;
    }

    public void TurnOver()
    {
		overAction?.Invoke();
        overAction = null;
	}
}
