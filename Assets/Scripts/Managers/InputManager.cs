using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class InputManager : MonoBehaviour
{
   public static InputManager manager;
   private ActionMap inputMap;



   public delegate void StartTouchEvent(Vector2 position, float time);
   public event StartTouchEvent OnStartTouch;
   public delegate void EndTouchEvent(Vector2 position, float time);
   public event EndTouchEvent OnEndTouch;

   private void Awake()
   {
      if (manager) Destroy(this);
      else manager = this;
      inputMap = new ActionMap();
   }

   private void OnEnable()
   {
      inputMap.Enable();
   }
   
   private void OnDisable()
   {
      inputMap.Disable();
   }

   private void Start()
   {
      inputMap.Touch.TouchPress.started += ctx => StartTouch(ctx);
      inputMap.Touch.TouchPress.started += ctx => EndTouch(ctx);
   }

   public Vector2 EndTouch(InputAction.CallbackContext ctx)
   {
      //Debug.Log("Touch Ended" + inputMap.Touch.TouchPosition.ReadValue<Vector2>());
      if (OnEndTouch != null) OnEndTouch(inputMap.Touch.TouchPosition.ReadValue<Vector2>(), (float)ctx.time);
      return inputMap.Touch.TouchPosition.ReadValue<Vector2>();
   }

   public Vector2 StartTouch(InputAction.CallbackContext ctx)
   {
      //Debug.Log("Touch started" + inputMap.Touch.TouchPosition.ReadValue<Vector2>());
      if (OnStartTouch != null) OnStartTouch(inputMap.Touch.TouchPosition.ReadValue<Vector2>(), (float)ctx.startTime);
      return inputMap.Touch.TouchPosition.ReadValue<Vector2>();
   }

   
   public Vector2 GetCurrentPos()
   {
      return inputMap.Touch.TouchPosition.ReadValue<Vector2>();
   }
   
   
   
}
