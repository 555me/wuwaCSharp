using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionCameraInputItem : UiPanelBase
{
	private enum EComponent
	{
		DragItem
	}

	private bool CanCameraInput;

	public bool CanPitchInput;

	private UiCameraInputComponent? UiCameraInputComponent;

	private UiCameraLogicComponent? UiCameraLogicComponent;

	private Nullable CurrentDragPosition;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIDraggableComponent)) };
	}

	protected void OnAddEventListener()
	{
		EventSystem.Instance.Add<UiCameraHandleData, UiCameraHandleData, string>(EEventName.OnPlayCameraAnimationStart, OnPlayCameraAnimationStart);
		EventSystem.Instance.Add<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandle, OnActivateUiCameraAnimationHandle);
		UUIDraggableComponent? draggable = GetDraggable(0);
		draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDragCallBack);
		draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDragCallBack);
		draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndDragCallBack);
		draggable.OnPointerScrollCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerScrollCallBack);
		InputDistributeController.Instance.BindAxis("UiLookUp", OnInputUiLookUp);
		InputDistributeController.Instance.BindAxis("UiTurn", OnInputUiTurn);
		InputDistributeController.Instance.BindAxis("UiIncrease", OnInputUiIncrease);
		InputDistributeController.Instance.BindAxis("UiReduce", OnInputUiReduce);
		InputDistributeController.Instance.BindTouches(new int[2] { 0, 1 }, OnTouch);
	}

	protected void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPlayCameraAnimationStart, (Delegate)new Action<UiCameraHandleData, UiCameraHandleData, string>(OnPlayCameraAnimationStart));
		EventSystem.Instance.Remove(EEventName.OnActivateUiCameraAnimationHandle, (Delegate)new Action<UiCameraHandleData>(OnActivateUiCameraAnimationHandle));
		UUIDraggableComponent? draggable = GetDraggable(0);
		((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerScrollCallBack).Unbind();
		InputDistributeController.Instance.UnBindAxis("UiLookUp", OnInputUiLookUp);
		InputDistributeController.Instance.UnBindAxis("UiTurn", OnInputUiTurn);
		InputDistributeController.Instance.UnBindAxis("UiIncrease", OnInputUiIncrease);
		InputDistributeController.Instance.UnBindAxis("UiReduce", OnInputUiReduce);
		InputDistributeController.Instance.UnBindTouches(new _003C_003Ez__ReadOnlyArray<int>(new int[2] { 0, 1 }), OnTouch);
	}

	protected override void OnStart()
	{
		InitCameraComponent();
	}

	protected override void OnBeforeShow()
	{
		OnActivateUiCameraAnimationHandle(null);
		OnAddEventListener();
	}

	protected override void OnBeforeHide()
	{
		UiCameraInputComponent?.Deactivate();
		OnRemoveEventListener();
		CanCameraInput = false;
	}

	protected override void OnBeforeDestroy()
	{
		DestroyCameraComponent();
	}

	public void OnPlayCameraAnimationStart(UiCameraHandleData uiCameraHandleData, UiCameraHandleData cameraHandleData, string arg3)
	{
		Pause();
	}

	public void Pause()
	{
		CanCameraInput = false;
		UiCameraInputComponent?.PauseTick();
	}

	private void InitCameraComponent()
	{
		UiCamera orCreateCamera = UiCameraModel.Instance.GetOrCreateCamera();
		UiCameraInputComponent = orCreateCamera.GetUiCameraComponent<UiCameraInputComponent>();
		UiCameraLogicComponent = orCreateCamera.GetUiCameraComponent<UiCameraLogicComponent>();
		SUiRoleCameraSetting? roleCameraConfig = UiRoleCameraConfig.Instance.GetRoleCameraConfig("声骸");
		UiCameraLogicComponent.InitDataByConfig(roleCameraConfig.Value);
	}

	private void DestroyCameraComponent()
	{
		UiCameraModel.Instance.GetOrCreateCamera();
		UiCameraInputComponent?.Deactivate();
		UiCameraInputComponent = null;
		UiCameraLogicComponent = null;
	}

	public void OnActivateUiCameraAnimationHandle(UiCameraHandleData uiCameraHandleData)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		CanCameraInput = CheckCanCameraInput();
		if (CanCameraInput && UiCameraInputComponent != null && UiCameraLogicComponent != null)
		{
			FVectorDouble sourceLocation = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("MonsterCase").Value, (ECollectActorType)1).D_K2_GetActorLocation();
			UiCameraLogicComponent.UpdateData(sourceLocation, 0f, 0f, 0f, 0f);
			UiCameraInputComponent.Activate();
			UiCameraInputComponent.ResumeTick();
		}
	}

	private bool CheckCanCameraInput()
	{
		return !UiCameraModel.Instance.IsPlayingAnimation();
	}

	private void OnPointerBeginDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (CanCameraInput)
		{
			CurrentDragPosition = eventData.GetLocalPointInPlane();
		}
	}

	private void OnPointerDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (!CanCameraInput || TouchFingerManager.Instance.GetTouchFingerCount() > 1 || InputSettings.Instance.IsInputKeyDown("RightMouseButton"))
		{
			CurrentDragPosition = null;
			return;
		}
		Nullable currentDragPosition = CurrentDragPosition;
		CurrentDragPosition = eventData.GetLocalPointInPlane();
		if (currentDragPosition.HasValue)
		{
			float num = CurrentDragPosition.Value.X - currentDragPosition.Value.X;
			if (num != 0f)
			{
				UiCameraInputComponent.AddYawInput(num);
			}
			float num2 = CurrentDragPosition.Value.Y - currentDragPosition.Value.Y;
			if (num2 != 0f && CanPitchInput)
			{
				UiCameraInputComponent.AddPitchInput(num2);
			}
		}
	}

	private void OnPointerEndDragCallBack(ULGUIPointerEventData? eventData)
	{
		if (CanCameraInput)
		{
			CurrentDragPosition = null;
		}
	}

	private void OnInputUiLookUp(string axisName, float value, InputIdentification _)
	{
		if (value != 0f && CanCameraInput && Info.Instance.IsInGamepad() && CanPitchInput)
		{
			UiCameraInputComponent.AddPitchInput(0f - value);
		}
	}

	private void OnInputUiTurn(string axisName, float value, InputIdentification _)
	{
		if (value != 0f && CanCameraInput && Info.Instance.IsInGamepad())
		{
			UiCameraInputComponent.AddYawInput(value);
		}
	}

	private void OnPointerScrollCallBack(ULGUIPointerEventData? eventData)
	{
		if (CanCameraInput && eventData.scrollAxisValue != 0f)
		{
			UiCameraInputComponent.AddZoomInput(0f - eventData.scrollAxisValue);
		}
	}

	private void OnInputUiIncrease(string axisName, float value, InputIdentification _)
	{
		if (value != 0f && CanCameraInput && Info.Instance.IsInGamepad())
		{
			UiCameraInputComponent.AddZoomInput(value);
		}
	}

	private void OnInputUiReduce(string axisName, float value, InputIdentification _)
	{
		if (value != 0f && CanCameraInput && Info.Instance.IsInGamepad())
		{
			UiCameraInputComponent.AddZoomInput(value);
		}
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification _)
	{
		if (CanCameraInput && touchData.TouchType == InputDistributeDefine.ETouchType.TouchMove)
		{
			TouchMoved();
		}
	}

	private void TouchMoved()
	{
		if (TouchFingerManager.Instance.GetTouchFingerCount() > 1)
		{
			float fingerExpandCloseValue = TouchFingerManager.Instance.GetFingerExpandCloseValue(EFingerIndex.One, EFingerIndex.Two);
			UiCameraInputComponent.AddZoomInput(0f - fingerExpandCloseValue);
		}
	}
}
