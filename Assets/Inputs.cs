using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class Inputs : MonoBehaviour
{
    public static Inputs manager;
    public Touch touch;
    private void Awake()
    {
        if (manager == null) manager = this;
        else Destroy(this);
        EnhancedTouchSupport.Enable();
    }

    private void Update()
    {
        if(Touch.activeTouches.Count <= 0) return;
        touch = Touch.activeTouches[0];
        switch (touch.phase)
        {
            case TouchPhase.None:
                break;
            case TouchPhase.Began:
                break;
            case TouchPhase.Moved:
                break;
            case TouchPhase.Ended:
                break;
            case TouchPhase.Canceled:
                break;
            case TouchPhase.Stationary:
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}
