using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ProjectPuzzle;

public class ProjectorPuzzleView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ProjectorPuzzleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ProjectorPuzzleView projectorPuzzleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					projectorPuzzleView.CaptionItem = new PopupCaptionItem();
					UniTask val = projectorPuzzleView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)projectorPuzzleView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				projectorPuzzleView.CaptionItem.SetHelpBtnActive(state: true);
				projectorPuzzleView.CaptionItem.SetCloseCallBack(projectorPuzzleView.OnCloseButtonClick);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private UUIDraggableComponent? DragComponent;

	private UUIItem? DragItem;

	private bool IsInputEnable;

	private bool IsPointerInput;

	private bool HasBindGamepadInput;

	private float LookUpValue;

	private float TurnValue;

	private float RollInputValue;

	private float GamepadRollValue;

	private bool IsRollUpPressed;

	private bool IsRollDownPressed;

	private readonly Vector2D DragSize = Vector2D.Create();

	private PopupCaptionItem? CaptionItem;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnResetButtonClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		DragComponent = GetDraggable(1);
		UUIDraggableComponent? dragComponent = DragComponent;
		object obj;
		if (dragComponent == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)dragComponent).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		}
		DragItem = (UUIItem?)((obj is UUIItem) ? obj : null);
		IsInputEnable = true;
		AddInputEventListener();
	}

	protected override void OnBeforeDestroy()
	{
		ClearInput();
		ProjectorPuzzleController.CloseGameplay(callFinishCallback: true, closeView: false);
	}

	protected override void OnTick(float delta)
	{
		float rollInput;
		if (IsInputEnable)
		{
			rollInput = (Info.Instance.IsInGamepad() ? GamepadRollValue : RollInputValue);
		}
		else
		{
			rollInput = 0f;
		}
		ProjectorPuzzleController.Update(delta, rollInput);
		UpdateGamepadInput(delta);
	}

	private void AddInputEventListener()
	{
		UUIDraggableComponent dragComponent = DragComponent;
		if (dragComponent != null && ((UnrealObject)dragComponent).IsValid())
		{
			dragComponent.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBegin);
			dragComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDrag);
			dragComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEnd);
			dragComponent.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBegin);
			dragComponent.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEnd);
			dragComponent.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEnd);
		}
		UUIButtonComponent button = GetButton(4);
		if (button != null && ((UnrealObject)button).IsValid())
		{
			button.OnPointDownCallBack.Bind((Action)OnRollUpButtonPress);
			button.OnPointCancelCallBack.Bind((Action)OnRollUpButtonRelease);
			button.OnPointUpCallBack.Bind((Action)OnRollUpButtonRelease);
		}
		UUIButtonComponent button2 = GetButton(5);
		if (button2 != null && ((UnrealObject)button2).IsValid())
		{
			button2.OnPointDownCallBack.Bind((Action)OnRollDownButtonPress);
			button2.OnPointCancelCallBack.Bind((Action)OnRollDownButtonRelease);
			button2.OnPointUpCallBack.Bind((Action)OnRollDownButtonRelease);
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
		UUIButtonComponent button = GetButton(4);
		if (button != null && ((UnrealObject)button).IsValid())
		{
			((FScriptDelegate)button.OnPointDownCallBack).Unbind();
			((FScriptDelegate)button.OnPointCancelCallBack).Unbind();
			((FScriptDelegate)button.OnPointUpCallBack).Unbind();
		}
		UUIButtonComponent button2 = GetButton(5);
		if (button2 != null && ((UnrealObject)button2).IsValid())
		{
			((FScriptDelegate)button2.OnPointDownCallBack).Unbind();
			((FScriptDelegate)button2.OnPointCancelCallBack).Unbind();
			((FScriptDelegate)button2.OnPointUpCallBack).Unbind();
		}
		SetGamepadInputEnable(enable: false);
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
	}

	private void ClearInput()
	{
		RemoveInputEventListener();
		IsInputEnable = false;
		EndInput();
	}

	private void EndInput()
	{
		IsPointerInput = false;
		LookUpValue = 0f;
		TurnValue = 0f;
		RollInputValue = 0f;
		GamepadRollValue = 0f;
		IsRollUpPressed = false;
		IsRollDownPressed = false;
		ProjectorPuzzleController.EndInput();
	}

	private bool TryGetDragSize(Vector2D outValue)
	{
		UUIItem dragItem = DragItem;
		if (dragItem == null || !((UnrealObject)dragItem).IsValid())
		{
			outValue.Reset();
			return false;
		}
		float width = dragItem.GetWidth();
		float height = dragItem.GetHeight();
		if (width <= 0f || height <= 0f)
		{
			outValue.Reset();
			return false;
		}
		outValue.X = width;
		outValue.Y = height;
		return true;
	}

	private void OnPointerBegin(ULGUIPointerEventData? eventData)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null && IsInputEnable && TryGetDragSize(DragSize))
		{
			IsPointerInput = true;
			FVector localPointInPlane = eventData.GetLocalPointInPlane();
			ProjectorPuzzleController.BeginInput(localPointInPlane.X, localPointInPlane.Y, DragSize.X, DragSize.Y);
		}
	}

	private void OnPointerDrag(ULGUIPointerEventData? eventData)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null && IsInputEnable && TryGetDragSize(DragSize))
		{
			FVector localPointInPlane = eventData.GetLocalPointInPlane();
			ProjectorPuzzleController.UpdateInput(localPointInPlane.X, localPointInPlane.Y, DragSize.X, DragSize.Y);
		}
	}

	private void OnPointerEnd(ULGUIPointerEventData? eventData)
	{
		if (IsInputEnable)
		{
			IsPointerInput = false;
			ProjectorPuzzleController.EndInput();
		}
	}

	private void OnResetButtonClick()
	{
		if (IsInputEnable)
		{
			EndInput();
			ProjectorPuzzleController.ResetGameplay();
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		EndInput();
		SetGamepadInputEnable(Info.Instance.IsInGamepad());
	}

	private void OnCloseButtonClick()
	{
		CloseMe();
	}

	private void SetGamepadInputEnable(bool enable)
	{
		if (enable)
		{
			if (!HasBindGamepadInput)
			{
				InputDistributeController.Instance.BindAxis("UiMoveForward", OnInputUiLookUp);
				InputDistributeController.Instance.BindAxis("UiMoveRight", OnInputUiTurn);
				InputDistributeController.Instance.BindAxis("UiTurn", OnInputUiMoveRight);
				HasBindGamepadInput = true;
			}
		}
		else if (HasBindGamepadInput)
		{
			InputDistributeController.Instance.UnBindAxis("UiMoveForward", OnInputUiLookUp);
			InputDistributeController.Instance.UnBindAxis("UiMoveRight", OnInputUiTurn);
			InputDistributeController.Instance.UnBindAxis("UiTurn", OnInputUiMoveRight);
			HasBindGamepadInput = false;
		}
	}

	private void OnInputUiLookUp(string axisName, float value, InputIdentification inputIdentification)
	{
		if (Info.Instance.IsInGamepad() && value != LookUpValue)
		{
			LookUpValue = value;
		}
	}

	private void OnInputUiTurn(string axisName, float value, InputIdentification inputIdentification)
	{
		if (Info.Instance.IsInGamepad() && value != TurnValue)
		{
			TurnValue = value;
		}
	}

	private void OnInputUiMoveRight(string axisName, float value, InputIdentification inputIdentification)
	{
		if (Info.Instance.IsInGamepad() && value != GamepadRollValue)
		{
			GamepadRollValue = value;
		}
	}

	private void OnRollUpButtonPress()
	{
		if (IsInputEnable && !Info.Instance.IsInGamepad() && !IsRollUpPressed)
		{
			IsRollUpPressed = true;
			UpdateRollInputValue();
		}
	}

	private void OnRollUpButtonRelease()
	{
		if (IsRollUpPressed)
		{
			IsRollUpPressed = false;
			UpdateRollInputValue();
		}
	}

	private void OnRollDownButtonPress()
	{
		if (IsInputEnable && !Info.Instance.IsInGamepad() && !IsRollDownPressed)
		{
			IsRollDownPressed = true;
			UpdateRollInputValue();
		}
	}

	private void OnRollDownButtonRelease()
	{
		if (IsRollDownPressed)
		{
			IsRollDownPressed = false;
			UpdateRollInputValue();
		}
	}

	private void UpdateRollInputValue()
	{
		RollInputValue = (IsRollUpPressed ? (-1) : 0) + (IsRollDownPressed ? 1 : 0);
	}

	private void UpdateGamepadInput(float delta)
	{
		if (IsInputEnable && !IsPointerInput && Info.Instance.IsInGamepad())
		{
			float turnValue = TurnValue;
			float lookUpValue = LookUpValue;
			if (!((double)Math.Abs(turnValue) <= 1E-08) || !((double)Math.Abs(lookUpValue) <= 1E-08))
			{
				ProjectorPuzzleController.UpdateStickRotation(turnValue, lookUpValue, delta);
			}
		}
	}
}
