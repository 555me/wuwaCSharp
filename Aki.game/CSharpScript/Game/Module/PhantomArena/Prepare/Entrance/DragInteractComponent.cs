using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class DragInteractComponent
{
	private readonly UUIDraggableComponent? Draggable;

	private readonly Action<Vector2D>? CallbackOnDrag;

	private readonly Action? CallbackOnDown;

	private readonly Action<Vector2D>? CallbackOnInertia;

	private bool Dragging;

	private bool MultiFingerControl;

	private double LastMultiTouchEndTime;

	private string ZoomAxis = "";

	private bool JoystickMovingRight;

	private bool JoystickMovingForward;

	private bool JoystickFocus;

	private Vector2D? PrevPointerDownPosition;

	private Vector2D? PointerDeltaPosition;

	private double PointerDownTime;

	private Dictionary<int, InputDistributeDefine.ITouchData>? TouchMap;

	private readonly Vector2D InternalMultiTouchOriginCenter = Vector2D.Create();

	public bool IsJoystickZoom => ZoomAxis != "";

	public Vector2D MultiTouchOriginCenter => InternalMultiTouchOriginCenter;

	public bool IsDragging => Dragging;

	private Vector2D DragSize
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			UUIDraggableComponent? draggable = Draggable;
			double num = ((draggable != null) ? ((ULGUIBehaviour)draggable).RootUIComp.Get().Width : 0f);
			UUIDraggableComponent? draggable2 = Draggable;
			return Vector2D.Create(num, (double)((draggable2 != null) ? ((ULGUIBehaviour)draggable2).RootUIComp.Get().Height : 0f));
		}
	}

	public bool IsJoystickMoving
	{
		get
		{
			if (!JoystickMovingRight)
			{
				return JoystickMovingForward;
			}
			return true;
		}
	}

	public bool IsJoystickFocus => JoystickFocus;

	public bool IsMultiFingerControl
	{
		get
		{
			return MultiFingerControl;
		}
		set
		{
			if (value != MultiFingerControl && (value || TouchMap.Count <= 0))
			{
				MultiFingerControl = value;
				if (!MultiFingerControl)
				{
					LastMultiTouchEndTime = Time.Instance.NowSeconds;
				}
			}
		}
	}

	public DragInteractComponent(IDragInteractParam param)
	{
		Draggable = param.Draggable;
		CallbackOnDown = param.CallbackOnDown;
		CallbackOnDrag = param.CallbackOnDrag;
		CallbackOnInertia = param.CallbackOnInertia;
		TouchMap = new Dictionary<int, InputDistributeDefine.ITouchData>();
		Draggable.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDown);
		Draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDrag);
		Draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
		Draggable.OnPointerScrollCallBack.Bind((Action<ULGUIPointerEventData>)OnWheelAxisInput);
		PointerDeltaPosition = Vector2D.Create();
		PrevPointerDownPosition = Vector2D.Create();
	}

	public void SetJoystickFocus(bool value)
	{
		JoystickFocus = value;
	}

	public void Enable()
	{
		AddEventListener();
	}

	public void Disable()
	{
		RemoveEventListener();
	}

	private void AddEventListener()
	{
		InputDistributeController.Instance.BindTouches(new int[2] { 0, 1 }, OnTouch);
		EventSystem.Instance.Add<float>(EEventName.NavigationTriggerMapForward, OnUiForwardInput);
		EventSystem.Instance.Add<float>(EEventName.NavigationTriggerMapRight, OnUiRightInput);
		EventSystem.Instance.Add<string, float>(EEventName.NavigationTriggerMapZoom, OnHandleTriggerInput);
	}

	private void RemoveEventListener()
	{
		InputDistributeController.Instance.UnBindTouches(new int[2] { 0, 1 }, OnTouch);
		EventSystem.Instance.Remove(EEventName.NavigationTriggerMapForward, (Delegate)new Action<float>(OnUiForwardInput));
		EventSystem.Instance.Remove(EEventName.NavigationTriggerMapRight, (Delegate)new Action<float>(OnUiRightInput));
		EventSystem.Instance.Remove(EEventName.NavigationTriggerMapZoom, (Delegate)new Action<string, float>(OnHandleTriggerInput));
	}

	private void OnPointerDown(ULGUIPointerEventData? eventData)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Dragging = false;
		if (eventData != null && !IsMultiFingerControl)
		{
			Vector2D val = MousePositionConvertToLgui(eventData.pointerPosition.X, eventData.pointerPosition.Y);
			PrevPointerDownPosition.DeepCopy(val);
			PointerDownTime = Time.Instance.NowSeconds;
			CallbackOnDown?.Invoke();
		}
	}

	private void OnPointerDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (eventData == null || IsMultiFingerControl || TouchMap.Count > 1)
		{
			Dragging = false;
			PointerDeltaPosition.Reset();
			return;
		}
		Dragging = true;
		Vector2D val = MousePositionConvertToLgui(eventData.pointerPosition.X, eventData.pointerPosition.Y);
		Vector2D val2 = Vector2D.Create(val.X, val.Y).SubtractionEqual(PrevPointerDownPosition);
		if (val2.X != 0.0 || val2.Y != 0.0)
		{
			PointerDeltaPosition.DeepCopy(val2);
			PrevPointerDownPosition.DeepCopy(val);
			CallbackOnDrag?.Invoke(PointerDeltaPosition);
		}
	}

	private void OnPointerUp(ULGUIPointerEventData? eventData)
	{
		double nowSeconds = Time.Instance.NowSeconds;
		if (!IsMultiFingerControl && !(nowSeconds - LastMultiTouchEndTime < 0.5))
		{
			Dragging = false;
			DragInertia();
		}
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification _)
	{
		InputDistributeDefine.ETouchType touchType = touchData.TouchType;
		int touchId = int.Parse(touchIdName);
		switch (touchType)
		{
		case InputDistributeDefine.ETouchType.TouchBegin:
			TouchTrigger(bTouchPress: true, touchId, touchData);
			break;
		case InputDistributeDefine.ETouchType.TouchEnd:
			TouchTrigger(bTouchPress: false, touchId);
			break;
		}
	}

	private void OnWheelAxisInput(ULGUIPointerEventData? eventData)
	{
	}

	private void TouchTrigger(bool bTouchPress, int touchId, InputDistributeDefine.ITouchData? touchData = null)
	{
		if (bTouchPress)
		{
			if (LguiEventSystemManager.Instance.IsPressComponentIsValid(touchId))
			{
				TouchMap[touchId] = touchData;
			}
		}
		else
		{
			TouchMap.Remove(touchId);
		}
		InternalMultiTouchOriginCenter.Reset();
		foreach (InputDistributeDefine.ITouchData value in TouchMap.Values)
		{
			Vector2D val = Vector2D.Create(value.TouchPosition.X, value.TouchPosition.Y);
			InternalMultiTouchOriginCenter.AdditionEqual(val);
		}
		if (TouchMap.Count > 0)
		{
			InternalMultiTouchOriginCenter.DivisionEqual((double)TouchMap.Count);
		}
	}

	private Vector2D MousePositionConvertToLgui(double x, double y)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Vector2D val = Vector2D.Create(x, y);
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		FVector2D val2 = val.ToUeVector2D(false);
		val.FromUeVector2D((IVector2D)(object)canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val2));
		return val;
	}

	private void DragInertia()
	{
		if (PointerDeltaPosition.X != 0.0 || PointerDeltaPosition.Y != 0.0)
		{
			double num = Time.Instance.NowSeconds - PointerDownTime;
			double num2 = PointerDeltaPosition.Size();
			double num3 = 2.0 * num2 / (num * num) * num;
			if (!DragSize.IsNearlyZero(9.999999747378752E-05))
			{
				num3 = MathCommon.Clamp(num3, 0.0, DragSize.Size());
			}
			if (!PointerDeltaPosition.Normalize(0.0))
			{
				PointerDeltaPosition.Reset();
				return;
			}
			Vector2D val = Vector2D.Create();
			PointerDeltaPosition.Multiply(num3, val);
			CallbackOnInertia?.Invoke(val);
			PointerDeltaPosition.Reset();
		}
	}

	private void OnHandleTriggerInput(string axisName, float value)
	{
		if (value == 0f)
		{
			if (ZoomAxis == axisName)
			{
				ZoomAxis = "";
			}
		}
		else
		{
			ZoomAxis = axisName;
		}
	}

	private void OnUiForwardInput(float value)
	{
		if (value == 0f)
		{
			JoystickMovingForward = false;
			return;
		}
		JoystickMovingForward = true;
		JoystickFocus = false;
	}

	private void OnUiRightInput(float value)
	{
		if (value == 0f)
		{
			JoystickMovingRight = false;
			return;
		}
		JoystickMovingRight = true;
		JoystickFocus = false;
	}
}
