using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraInputBinding
{
	private UiCameraInputBindingData? Data;

	private UiCameraInputComponent? CameraInputComponent;

	private Nullable CurrentDragPosition;

	private bool IsBound;

	public void Configure(UiCameraInputBindingData data)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		int num;
		if (IsBound)
		{
			num = ((Data?.DragComponent != data.DragComponent) ? 1 : 0);
			if (num != 0)
			{
				Unbind();
			}
		}
		else
		{
			num = 0;
		}
		Data = data;
		CameraInputComponent = UiCameraModel.Instance.GetOrCreateCamera().GetMode<UiCameraNormalMode>().GetComponent<UiCameraInputComponent>();
		if (num != 0)
		{
			Bind();
		}
		else if (IsBound)
		{
			CameraInputComponent.Bind(this, data.CameraSettingConfig, data.CameraOffsetConfig, data.SourceLocation);
		}
	}

	public void Bind()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (!IsBound && Data != null && CameraInputComponent != null)
		{
			IsBound = true;
			CameraInputComponent.Bind(this, Data.CameraSettingConfig, Data.CameraOffsetConfig, Data.SourceLocation);
			UUIDraggableComponent dragComponent = Data.DragComponent;
			dragComponent.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDrag);
			dragComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDrag);
			dragComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndDrag);
			dragComponent.OnPointerScrollCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerScroll);
			EventSystem.Instance.Add<float>(EEventName.NavigationTriggerRoleLookUp, OnGamepadLookUp);
			EventSystem.Instance.Add<float>(EEventName.NavigationTriggerRoleTurn, OnGamepadTurn);
			EventSystem.Instance.Add<string, float>(EEventName.NavigationTriggerRoleZoom, OnGamepadZoom);
			EventSystem.Instance.Add(EEventName.NavigationTriggerRoleReset, (Action)OnGamepadReset);
			InputDistributeController.Instance.BindTouches(new int[2] { 0, 1 }, OnTouch);
		}
	}

	public void Unbind()
	{
		if (IsBound)
		{
			IsBound = false;
			CurrentDragPosition = null;
			CameraInputComponent?.Unbind(this);
			if (Data != null)
			{
				UUIDraggableComponent dragComponent = Data.DragComponent;
				((FScriptDelegate)dragComponent.OnPointerBeginDragCallBack).Unbind();
				((FScriptDelegate)dragComponent.OnPointerDragCallBack).Unbind();
				((FScriptDelegate)dragComponent.OnPointerEndDragCallBack).Unbind();
				((FScriptDelegate)dragComponent.OnPointerScrollCallBack).Unbind();
			}
			EventSystem.Instance.Remove(EEventName.NavigationTriggerRoleLookUp, (Delegate)new Action<float>(OnGamepadLookUp));
			EventSystem.Instance.Remove(EEventName.NavigationTriggerRoleTurn, (Delegate)new Action<float>(OnGamepadTurn));
			EventSystem.Instance.Remove(EEventName.NavigationTriggerRoleZoom, (Delegate)new Action<string, float>(OnGamepadZoom));
			EventSystem.Instance.Remove(EEventName.NavigationTriggerRoleReset, (Action)OnGamepadReset);
			InputDistributeController.Instance.UnBindTouches(new int[2] { 0, 1 }, OnTouch);
		}
	}

	private void OnPointerBeginDrag(ULGUIPointerEventData eventData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		CurrentDragPosition = eventData.GetLocalPointInPlane();
	}

	private void OnPointerDrag(ULGUIPointerEventData eventData)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		if (TouchFingerManager.Instance.GetTouchFingerCount() > 1 || InputSettings.Instance.IsInputKeyDown("RightMouseButton"))
		{
			CurrentDragPosition = null;
			return;
		}
		Nullable currentDragPosition = CurrentDragPosition;
		CurrentDragPosition = eventData.GetLocalPointInPlane();
		if (currentDragPosition.HasValue)
		{
			CameraInputComponent?.AddYawInput(this, CurrentDragPosition.Value.X - currentDragPosition.Value.X);
			CameraInputComponent?.AddPitchInput(this, CurrentDragPosition.Value.Y - currentDragPosition.Value.Y);
		}
	}

	private void OnPointerEndDrag(ULGUIPointerEventData eventData)
	{
		CurrentDragPosition = null;
	}

	private void OnPointerScroll(ULGUIPointerEventData eventData)
	{
		CameraInputComponent?.AddZoomInput(this, 0f - eventData.scrollAxisValue);
	}

	private void OnGamepadLookUp(float value)
	{
		if (value != 0f && Info.Instance.IsInGamepad())
		{
			CameraInputComponent?.AddPitchInput(this, 0f - value);
		}
	}

	private void OnGamepadTurn(float value)
	{
		if (value != 0f && Info.Instance.IsInGamepad())
		{
			CameraInputComponent?.AddYawInput(this, value);
		}
	}

	private void OnGamepadZoom(string axisName, float value)
	{
		if (value != 0f && Info.Instance.IsInGamepad())
		{
			CameraInputComponent?.AddZoomInput(this, value);
		}
	}

	private void OnGamepadReset()
	{
		UiCameraInputComponent? cameraInputComponent = CameraInputComponent;
		if (cameraInputComponent != null && cameraInputComponent.CanReceiveInput(this))
		{
			UiCameraHandleData lastHandleData = UiCameraModel.Instance.GetLastHandleData();
			if (lastHandleData != null)
			{
				UiCameraModel.Instance.PushCameraHandleByHandleName(lastHandleData.GetHandleName(), blend: true, playSequence: true, "1001");
			}
		}
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification identification)
	{
		if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchMove && TouchFingerManager.Instance.GetTouchFingerCount() > 1)
		{
			float fingerExpandCloseValue = TouchFingerManager.Instance.GetFingerExpandCloseValue(EFingerIndex.One, EFingerIndex.Two);
			CameraInputComponent?.AddZoomInput(this, 0f - fingerExpandCloseValue);
		}
	}
}
