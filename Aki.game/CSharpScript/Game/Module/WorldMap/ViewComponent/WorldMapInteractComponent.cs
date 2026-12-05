using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.Base;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Ui;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Module.WorldMap.ViewComponent;

public class WorldMapInteractComponent(OneOf<MapComponent, MapComponentContainer, MapEntity> parent) : MapComponent(parent)
{
	private const float MULTI_TOUCH_DELAY_TIME = 0.5f;

	private const float SCALE_STEP = 0.05f;

	private bool Dragging;

	private bool MultiFingerControl;

	private double LastMultiTouchEndTime;

	private bool JoystickMovingRight;

	private bool JoystickMovingForward;

	private bool JoystickFocus;

	private string ZoomAxis = string.Empty;

	private readonly Vector2D InternalMultiTouchOriginCenter = Vector2D.Create();

	private Vector2D? PrevPointerDownPosition;

	private Vector2D? PointerDeltaPosition;

	private double PointerDownTime;

	private Dictionary<int, InputDistributeDefine.ITouchData>? TouchMap;

	public override EMapComponent ComponentType => EMapComponent.WorldMapInteract;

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

	public Vector2D MultiTouchOriginCenter => InternalMultiTouchOriginCenter;

	public bool IsDragging => Dragging;

	public bool IsMultiFingerControl
	{
		get
		{
			return MultiFingerControl;
		}
		set
		{
			if (value == MultiFingerControl)
			{
				return;
			}
			if (!value)
			{
				Dictionary<int, InputDistributeDefine.ITouchData>? touchMap = TouchMap;
				if (touchMap != null && touchMap.Count > 0)
				{
					return;
				}
			}
			MultiFingerControl = value;
			if (!MultiFingerControl)
			{
				LastMultiTouchEndTime = Time.Instance.NowSeconds;
			}
		}
	}

	public bool IsJoystickZoom => !string.IsNullOrEmpty(ZoomAxis);

	private WorldMapUiEntity? WorldMapUiComponent
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if (!(Parent.AsT3 is WorldMapUiEntity result))
			{
				LogError((ELogAuthor)64, "[地图系统]->二级界面组件没有附加到容器下！", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return result;
		}
	}

	private UKuroWorldMapUIParams? UiParams => WorldMapUiComponent?.UiParams;

	private FVector2D ViewportSize
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return WorldMapUiComponent.ViewPortSize;
		}
	}

	protected override void OnAdd()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		BaseMap? baseMap = WorldMapUiComponent?.Map;
		object obj;
		if (baseMap == null)
		{
			obj = null;
		}
		else
		{
			AActor? rootActor = baseMap.GetRootActor();
			obj = ((rootActor != null) ? rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass())) : null);
		}
		UUIDraggableComponent val = (UUIDraggableComponent)((obj is UUIDraggableComponent) ? obj : null);
		if (val != null)
		{
			TouchMap = new Dictionary<int, InputDistributeDefine.ITouchData>();
			PrevPointerDownPosition = Vector2D.Create();
			PointerDeltaPosition = Vector2D.Create();
			val.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDown);
			val.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDrag);
			val.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
			val.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)EndDrag);
			val.OnPointerScrollCallBack.Bind((Action<ULGUIPointerEventData>)OnWheelAxisInput);
		}
	}

	protected override void OnEnable()
	{
		AddEventListener();
	}

	protected override void OnDisable()
	{
		RemoveEventListener();
	}

	protected override void OnRemove()
	{
		PrevPointerDownPosition = null;
		PointerDeltaPosition = null;
	}

	public void SetJoystickFocus(bool value)
	{
		JoystickFocus = value;
	}

	private void AddEventListener()
	{
		InputDistributeController.Instance.BindTouches(new int[2] { 0, 1 }, OnTouch);
		EventSystem.Instance.Add(EEventName.NavigationTriggerMapForward, (Delegate)new Action<float>(OnUiForwardInput));
		EventSystem.Instance.Add(EEventName.NavigationTriggerMapRight, (Delegate)new Action<float>(OnUiRightInput));
		EventSystem.Instance.Add(EEventName.NavigationTriggerMapZoom, (Delegate)new Action<string, float>(OnHandleTriggerInput));
	}

	private void RemoveEventListener()
	{
		InputDistributeController.Instance.UnBindTouches(new _003C_003Ez__ReadOnlyArray<int>(new int[2] { 0, 1 }), OnTouch);
		EventSystem.Instance.Remove(EEventName.NavigationTriggerMapForward, (Delegate)new Action<float>(OnUiForwardInput));
		EventSystem.Instance.Remove(EEventName.NavigationTriggerMapRight, (Delegate)new Action<float>(OnUiRightInput));
		EventSystem.Instance.Remove(EEventName.NavigationTriggerMapZoom, (Delegate)new Action<string, float>(OnHandleTriggerInput));
	}

	public void CheckTouch()
	{
		if (TouchMap == null)
		{
			return;
		}
		TouchMap.TryGetValue(0, out InputDistributeDefine.ITouchData value);
		TouchMap.TryGetValue(1, out InputDistributeDefine.ITouchData value2);
		IsMultiFingerControl = value != null && value2 != null;
		if (IsMultiFingerControl)
		{
			(EFingerExpandCloseType, float) fingerExpandCloseType = TouchFingerManager.Instance.GetFingerExpandCloseType(EFingerIndex.One, EFingerIndex.Two);
			var (eFingerExpandCloseType, _) = fingerExpandCloseType;
			if ((uint)(eFingerExpandCloseType - 1) <= 1u)
			{
				EventSystem.Instance.Emit(EEventName.WorldMapFingerExpandClose, fingerExpandCloseType.Item2, EMapScaleSetType.FingerExpandClose);
			}
		}
	}

	private void OnPointerDown(ULGUIPointerEventData? eventData)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Dragging = false;
		Vector2D? pointerDeltaPosition = PointerDeltaPosition;
		if (pointerDeltaPosition != null)
		{
			pointerDeltaPosition.Reset();
		}
		if (eventData != null && !IsMultiFingerControl && CheckPointInScope(eventData.pointerPosition))
		{
			Vector2D val = MousePositionConverToLgui(eventData.pointerPosition.X, eventData.pointerPosition.Y);
			Vector2D? prevPointerDownPosition = PrevPointerDownPosition;
			if (prevPointerDownPosition != null)
			{
				prevPointerDownPosition.DeepCopy(val);
			}
			PointerDownTime = Time.Instance.NowSeconds;
			EventSystem.Instance.Emit(EEventName.WorldMapPointerDown);
		}
	}

	private void OnPointerDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (eventData == null || IsMultiFingerControl || (TouchMap?.Count ?? 0) > 1)
		{
			Dragging = false;
			Vector2D? pointerDeltaPosition = PointerDeltaPosition;
			if (pointerDeltaPosition != null)
			{
				pointerDeltaPosition.Reset();
			}
			return;
		}
		Dragging = true;
		Vector2D val = MousePositionConverToLgui(eventData.pointerPosition.X, eventData.pointerPosition.Y);
		Vector2D val2 = Vector2D.Create(val.X, val.Y);
		val2.SubtractionEqual(PrevPointerDownPosition);
		if (val2.X != 0.0 || val2.Y != 0.0)
		{
			PointerDeltaPosition.DeepCopy(val2);
			PrevPointerDownPosition.DeepCopy(val);
			EventSystem.Instance.Emit<Vector2D>(EEventName.WorldMapPointerDrag, PointerDeltaPosition);
		}
	}

	private void OnPointerUp(ULGUIPointerEventData? eventData)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		double nowSeconds = Time.Instance.NowSeconds;
		if (IsMultiFingerControl || nowSeconds - LastMultiTouchEndTime < 0.5)
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)87, "正在进行双指缩放", default(ReadOnlySpan<(string, object)>));
		}
		else if (Dragging)
		{
			EndDrag(eventData);
		}
		else if (eventData != null && CheckPointInScope(eventData.pointerPosition))
		{
			EventSystem.Instance.Emit<ULGUIPointerEventData>(EEventName.WorldMapPointerUp, eventData);
		}
	}

	private void EndDrag(ULGUIPointerEventData? eventData)
	{
		if (!Dragging)
		{
			return;
		}
		Dragging = false;
		if (IsMultiFingerControl || Time.Instance.NowSeconds - LastMultiTouchEndTime < 0.5)
		{
			Vector2D? pointerDeltaPosition = PointerDeltaPosition;
			if (pointerDeltaPosition != null)
			{
				pointerDeltaPosition.Reset();
			}
		}
		else
		{
			DragInertia();
		}
	}

	private void DragInertia()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (PointerDeltaPosition != null && (PointerDeltaPosition.X != 0.0 || PointerDeltaPosition.Y != 0.0))
		{
			double num = Time.Instance.NowSeconds - PointerDownTime;
			double num2 = PointerDeltaPosition.Size();
			double num3 = 2.0 * num2 / (num * num) * num;
			FVector2D uiViewportSize = LGuiExtension.GetUiViewportSize();
			if (!uiViewportSize.IsNearlyZero(0.0001f))
			{
				num3 = MathCommon.Clamp(num3, 0.0, (double)uiViewportSize.Size());
			}
			if (!PointerDeltaPosition.Normalize(0.0))
			{
				PointerDeltaPosition.Reset();
				return;
			}
			Vector2D val = Vector2D.Create();
			PointerDeltaPosition.Multiply(num3, val);
			EventSystem.Instance.Emit<Vector2D>(EEventName.WorldMapDragInertia, val);
			PointerDeltaPosition.Reset();
		}
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification identification)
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

	private void TouchTrigger(bool bTouchPress, int touchId, InputDistributeDefine.ITouchData? touchData = null)
	{
		if (bTouchPress)
		{
			if (LguiEventSystemManager.Instance.IsPressComponentIsValid(touchId) && touchData != null)
			{
				TouchMap[touchId] = touchData;
			}
		}
		else
		{
			TouchMap.Remove(touchId);
		}
		InternalMultiTouchOriginCenter.Reset();
		if (TouchMap == null)
		{
			return;
		}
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

	private void OnWheelAxisInput(ULGUIPointerEventData? eventData)
	{
		EventSystem.Instance.Emit(EEventName.WorldMapWheelAxisInput, eventData.scrollAxisValue * 0.05f, EMapScaleSetType.WheelInput);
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
		EventSystem instance = EventSystem.Instance;
		UKuroWorldMapUIParams? uiParams = UiParams;
		instance.Emit(EEventName.WorldMapJoystickMoveForward, (uiParams != null) ? ((0f - uiParams.GamePadMoveSpeed) * value) : 0f);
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
		EventSystem instance = EventSystem.Instance;
		UKuroWorldMapUIParams? uiParams = UiParams;
		instance.Emit(EEventName.WorldMapJoystickMoveRight, (uiParams != null) ? ((0f - uiParams.GamePadMoveSpeed) * value) : 0f);
	}

	private void OnHandleTriggerInput(string axisName, float value)
	{
		if (value == 0f)
		{
			if (ZoomAxis == axisName)
			{
				ZoomAxis = string.Empty;
			}
		}
		else
		{
			ZoomAxis = axisName;
			EventSystem.Instance.Emit(EEventName.WorldMapHandleTriggerAxisInput, 0.05f * value, EMapScaleSetType.Gamepad);
		}
	}

	private bool CheckPointInScope(FVector mousePos)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Vector2D val = MousePositionConverToLgui(mousePos.X, mousePos.Y);
		if (val.X < 0.0 || val.X > (double)ViewportSize.X)
		{
			return false;
		}
		if (val.Y < 0.0 || val.Y > (double)ViewportSize.Y)
		{
			return false;
		}
		return true;
	}

	private Vector2D MousePositionConverToLgui(float x, float y)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Vector2D val = Vector2D.Create((double)x, (double)y);
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		if (((uiRootItem != null) ? uiRootItem.GetCanvasScaler() : null) != null)
		{
			FVector2D val2 = val.ToUeVector2D(false);
			FVector2D val3 = uiRootItem.GetCanvasScaler().ConvertPositionFromViewportToLGUICanvas(ref val2);
			val.FromUeVector2D((IVector2D)(object)val3);
		}
		val.X = MathCommon.Clamp(val.X, 0.0, (double)ViewportSize.X);
		val.Y = MathCommon.Clamp(val.Y, 0.0, (double)ViewportSize.Y);
		return val;
	}
}
