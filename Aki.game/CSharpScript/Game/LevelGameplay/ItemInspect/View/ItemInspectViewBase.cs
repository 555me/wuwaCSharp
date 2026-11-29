using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.View;

public abstract class ItemInspectViewBase(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private readonly Vector2D TempInput = Vector2D.Create();

	private UUIDraggableComponent? DragComponent;

	private bool IsInputEnable;

	private bool IsInputBegin;

	private bool HasBindGamepadInput;

	private float LookUpValue;

	private float TurnValue;

	private readonly Vector2D DragStickInput = Vector2D.Create();

	public void ExecuteModifyTipText(string text, Action onFinish)
	{
		onFinish();
	}

	public virtual void ExecuteTriggerDialogues(ITriggerDialogues @params, Action onFinish)
	{
		onFinish();
	}

	public virtual void ExecuteTriggerVoiceDialogues(ITriggerVoiceDialogues @params, Action onFinish)
	{
		onFinish();
	}

	protected override void OnTick(float delta)
	{
		ItemInspectController.Instance.UpdateItemInspect(delta);
	}

	protected void InitDrag(UUIDraggableComponent dragComponent)
	{
		DragComponent = dragComponent;
		AddInputEventListener();
		IsInputEnable = true;
		ItemInspectModel.Instance.OnDragInteractSuccess = OnDragSuccessCallback;
	}

	protected void ClearDrag()
	{
		RemoveInputEventListener();
		InputEnd();
		DragComponent = null;
		IsInputEnable = false;
		IsInputBegin = false;
		LookUpValue = 0f;
		TurnValue = 0f;
		DragStickInput.Reset();
		ItemInspectModel.Instance.OnDragInteractSuccess = null;
	}

	protected void SetInputEnable(bool enable)
	{
		IsInputEnable = enable;
		if (!enable)
		{
			InputEnd();
		}
	}

	protected bool IsInteractingItem()
	{
		return IsInputBegin;
	}

	protected virtual void HandleDragInteractSuccess(int tagId)
	{
		ItemInspectController.Instance.InteractPoint(tagId, () =>
		{
		});
	}

	private void OnDragSuccessCallback(int tagId)
	{
		HandleDragInteractSuccess(tagId);
	}

	private void AddInputEventListener()
	{
		UUIDraggableComponent dragComponent = DragComponent;
		if (dragComponent != null && ((UnrealObject)dragComponent).IsValid())
		{
			dragComponent.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginCallBack);
			dragComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDragCallBack);
			dragComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndCallBack);
			dragComponent.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDownCallBack);
			dragComponent.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndCallBack);
			dragComponent.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndCallBack);
		}
		SetGamepadInputEnable(Info.Instance.IsInGamepad());
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	private void RemoveInputEventListener()
	{
		UUIDraggableComponent dragComponent = DragComponent;
		if (dragComponent != null && ((UnrealObject)dragComponent).IsValid())
		{
			((FScriptDelegate)dragComponent.OnPointerBeginDragCallBack).Unbind();
			((FScriptDelegate)dragComponent.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)dragComponent.OnPointerEndDragCallBack).Unbind();
			((FScriptDelegate)dragComponent.OnPointerDownCallBack).Unbind();
			((FScriptDelegate)dragComponent.OnPointerCancelCallBack).Unbind();
			((FScriptDelegate)dragComponent.OnPointerUpCallBack).Unbind();
		}
		SetGamepadInputEnable(enable: false);
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	private void OnPointerDownCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null)
		{
			if (!ItemInspectController.Instance.IsCurrentStageDragInteraction())
			{
				OnPointerBeginCallBack(eventData);
			}
			else if (IsInputEnable)
			{
				FVector pointerPosition = eventData.pointerPosition;
				IsInputBegin = ItemInspectController.Instance.BeginDragInteraction(pointerPosition.X, pointerPosition.Y);
			}
		}
	}

	private void OnPointerBeginCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null && !ItemInspectController.Instance.IsCurrentStageDragInteraction())
		{
			FVector localPointInPlane = eventData.GetLocalPointInPlane();
			TempInput.X = 0.0;
			TempInput.Y = 0.0;
			ReceiveInput(TempInput, isGamePad: false);
			TempInput.X = localPointInPlane.X;
			TempInput.Y = localPointInPlane.Y;
		}
	}

	private void OnPointerDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (eventData == null)
		{
			return;
		}
		if (ItemInspectController.Instance.IsCurrentStageDragInteraction())
		{
			if (IsInputEnable && IsInputBegin)
			{
				FVector pointerPosition = eventData.pointerPosition;
				ItemInspectController.Instance.UpdateDragInteractionByPointer(pointerPosition.X, pointerPosition.Y);
			}
		}
		else
		{
			FVector localPointInPlane = eventData.GetLocalPointInPlane();
			Vector2D tempInput = TempInput;
			tempInput.X -= (double)localPointInPlane.X;
			TempInput.Y = (double)localPointInPlane.Y - TempInput.Y;
			ReceiveInput(TempInput, isGamePad: false);
			TempInput.X = localPointInPlane.X;
			TempInput.Y = localPointInPlane.Y;
		}
	}

	private void OnPointerEndCallBack(ULGUIPointerEventData? eventData)
	{
		if (!ItemInspectController.Instance.IsCurrentStageDragInteraction() || IsInputBegin)
		{
			InputEnd();
		}
	}

	private void OnInputControllerChange(EInputControllerType _, EInputControllerType __)
	{
		InputEnd();
		SetGamepadInputEnable(Info.Instance.IsInGamepad());
	}

	private void SetGamepadInputEnable(bool enable)
	{
		if (enable)
		{
			if (!HasBindGamepadInput)
			{
				InputDistributeController.Instance.BindAxis("UiLookUp", OnInputUiLookUp);
				InputDistributeController.Instance.BindAxis("UiTurn", OnInputUiTurn);
				InputDistributeController.Instance.BindAxis("UiMoveRight", OnInputUiMoveRight);
				InputDistributeController.Instance.BindAxis("UiMoveForward", OnInputUiMoveForward);
				HasBindGamepadInput = true;
			}
		}
		else if (HasBindGamepadInput)
		{
			InputDistributeController.Instance.UnBindAxis("UiLookUp", OnInputUiLookUp);
			InputDistributeController.Instance.UnBindAxis("UiTurn", OnInputUiTurn);
			InputDistributeController.Instance.UnBindAxis("UiMoveRight", OnInputUiMoveRight);
			InputDistributeController.Instance.UnBindAxis("UiMoveForward", OnInputUiMoveForward);
			HasBindGamepadInput = false;
		}
	}

	private void OnInputUiLookUp(string axisName, float value, InputIdentification inputIdentification)
	{
		if (Info.Instance.IsInGamepad() && value != LookUpValue)
		{
			LookUpValue = 0f - value;
			GamepadInputChange();
		}
	}

	private void OnInputUiTurn(string axisName, float value, InputIdentification inputIdentification)
	{
		if (Info.Instance.IsInGamepad() && value != TurnValue)
		{
			TurnValue = 0f - value;
			GamepadInputChange();
		}
	}

	private void OnInputUiMoveRight(string axisName, float value, InputIdentification inputIdentification)
	{
		if (Info.Instance.IsInGamepad())
		{
			DragStickInput.X = value;
			ForwardDragStickInput();
		}
	}

	private void OnInputUiMoveForward(string axisName, float value, InputIdentification inputIdentification)
	{
		if (Info.Instance.IsInGamepad())
		{
			DragStickInput.Y = value;
			ForwardDragStickInput();
		}
	}

	private void ForwardDragStickInput()
	{
		if (IsInputEnable && ItemInspectController.Instance.IsCurrentStageDragInteraction())
		{
			ItemInspectController.Instance.ReceiveDragGamepadInput(DragStickInput.X, DragStickInput.Y);
		}
		else
		{
			ItemInspectController.Instance.ReceiveDragGamepadInput(0.0, 0.0);
		}
	}

	private void GamepadInputChange()
	{
		if (!ItemInspectController.Instance.IsCurrentStageDragInteraction())
		{
			TempInput.X = TurnValue;
			TempInput.Y = LookUpValue;
			if (TempInput.IsNearlyZero(1E-08))
			{
				InputEnd();
			}
			else
			{
				ReceiveInput(TempInput, isGamePad: true);
			}
		}
	}

	private void ReceiveInput(Vector2D inputDirect, bool isGamePad)
	{
		if (IsInputEnable)
		{
			IsInputBegin = true;
			ItemInspectController.Instance.ReceiveRotateInput(inputDirect, isGamePad);
		}
	}

	private void InputEnd()
	{
		IsInputBegin = false;
		ItemInspectController.Instance.ResetRotateInput();
		ItemInspectController.Instance.ReceiveDragGamepadInput(0.0, 0.0);
		ItemInspectController.Instance.EndDragInteraction();
	}
}
