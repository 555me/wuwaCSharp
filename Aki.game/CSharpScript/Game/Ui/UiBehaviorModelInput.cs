using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiBehaviorModelInput : IUiBehavior
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnUiCreateAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnUiCreateAsync_003Ed__15>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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

	private const float GamepadAxisDeadZone = 0.1f;

	private const float DragAxisThreshold = 1f;

	private IUiModelInputData? Data;

	private UiModelInputDataComponent? InputDataComponent;

	private Nullable CurrentDragPosition;

	private bool IsInputEventListening;

	private bool IsGamepadInputActive;

	private float CurrentGamepadYaw;

	private float CurrentGamepadPitch;

	public bool CanModelInput = true;

	public Action? OnDragBegin;

	public Action? OnDragEnd;

	public Action? OnGamepadInputBegin;

	public Action? OnGamepadInputEnd;

	public void InitData(IUiModelInputData data)
	{
		Data = data;
		OnInitData();
	}

	[AsyncStateMachine(typeof(_003COnUiCreateAsync_003Ed__15))]
	public UniTask OnUiCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnUiCreateAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnUiCreateAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnUiStart()
	{
	}

	public void OnUiShow()
	{
		AddInputEventListener();
	}

	public void OnUiHide()
	{
		ResetInputState();
		RemoveInputEventListener();
	}

	public void OnDestroy()
	{
		ResetInputState();
		RemoveInputEventListener();
		Data = null;
		InputDataComponent = null;
	}

	private void OnInitData()
	{
		InputDataComponent = Data?.ModelBase.CheckGetComponent<UiModelInputDataComponent>();
	}

	private void ResetInputState()
	{
		CurrentDragPosition = null;
		if (IsGamepadInputActive)
		{
			IsGamepadInputActive = false;
			OnGamepadInputEnd?.Invoke();
		}
		CurrentGamepadYaw = 0f;
		CurrentGamepadPitch = 0f;
		InputDataComponent?.UpdateAxisInput(ERotateAxis.Pitch, 0f);
		InputDataComponent?.UpdateAxisInput(ERotateAxis.Yaw, 0f);
		InputDataComponent?.UpdateAxisInput(ERotateAxis.Roll, 0f);
	}

	protected void AddInputEventListener()
	{
		if (!IsInputEventListening && Data != null)
		{
			UUIDraggableComponent dragComponent = Data.DragComponent;
			dragComponent.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDragCallBack);
			dragComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDragCallBack);
			dragComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndDragCallBack);
			EventSystem.Instance.Add<float>(EEventName.NavigationTriggerRoleLookUp, OnInputUiLookUp);
			EventSystem.Instance.Add<float>(EEventName.NavigationTriggerRoleTurn, OnInputUiTurn);
			IsInputEventListening = true;
		}
	}

	protected void RemoveInputEventListener()
	{
		if (IsInputEventListening && Data != null)
		{
			UUIDraggableComponent dragComponent = Data.DragComponent;
			((FScriptDelegate)dragComponent.OnPointerBeginDragCallBack).Unbind();
			((FScriptDelegate)dragComponent.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)dragComponent.OnPointerEndDragCallBack).Unbind();
			EventSystem.Instance.Remove(EEventName.NavigationTriggerRoleLookUp, (Delegate)new Action<float>(OnInputUiLookUp));
			EventSystem.Instance.Remove(EEventName.NavigationTriggerRoleTurn, (Delegate)new Action<float>(OnInputUiTurn));
			IsInputEventListening = false;
		}
	}

	private void OnPointerBeginDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (CanModelInput)
		{
			CurrentDragPosition = ((eventData != null) ? new Nullable(eventData.GetLocalPointInPlane()) : ((Nullable)null));
			OnDragBegin?.Invoke();
		}
	}

	private void OnPointerDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (!CanModelInput || TouchFingerManager.Instance.GetTouchFingerCount() > 1)
		{
			CurrentDragPosition = null;
			ResetRotateAxisInput();
			return;
		}
		Nullable currentDragPosition = CurrentDragPosition;
		CurrentDragPosition = ((eventData != null) ? new Nullable(eventData.GetLocalPointInPlane()) : ((Nullable)null));
		if (currentDragPosition.HasValue && CurrentDragPosition.HasValue)
		{
			float value = CurrentDragPosition.Value.X - currentDragPosition.Value.X;
			float value2 = CurrentDragPosition.Value.Y - currentDragPosition.Value.Y;
			InputDataComponent?.UpdateAxisInput(ERotateAxis.Yaw, FilterDragAxisInput(value));
			InputDataComponent?.UpdateAxisInput(ERotateAxis.Pitch, FilterDragAxisInput(value2));
		}
	}

	private void OnPointerEndDragCallBack(ULGUIPointerEventData? _)
	{
		if (CanModelInput)
		{
			CurrentDragPosition = null;
			ResetRotateAxisInput();
			OnDragEnd?.Invoke();
		}
	}

	private void OnInputUiLookUp(float value)
	{
		if (CanModelInput && Info.Instance.IsInGamepad())
		{
			CurrentGamepadPitch = FilterGamepadAxisInput(value);
			InputDataComponent?.UpdateAxisInput(ERotateAxis.Pitch, CurrentGamepadPitch);
			UpdateGamepadInputState();
		}
	}

	private void OnInputUiTurn(float value)
	{
		if (CanModelInput && Info.Instance.IsInGamepad())
		{
			CurrentGamepadYaw = FilterGamepadAxisInput(value);
			InputDataComponent?.UpdateAxisInput(ERotateAxis.Yaw, CurrentGamepadYaw);
			UpdateGamepadInputState();
		}
	}

	private float FilterGamepadAxisInput(float value)
	{
		if (!(Math.Abs(value) < 0.1f))
		{
			return value;
		}
		return 0f;
	}

	private float FilterDragAxisInput(float value)
	{
		if (!(Math.Abs(value) < 1f))
		{
			return value;
		}
		return 0f;
	}

	private void UpdateGamepadInputState()
	{
		bool flag = CurrentGamepadYaw != 0f || CurrentGamepadPitch != 0f;
		if (flag && !IsGamepadInputActive)
		{
			IsGamepadInputActive = true;
			OnGamepadInputBegin?.Invoke();
		}
		else if (!flag && IsGamepadInputActive)
		{
			IsGamepadInputActive = false;
			OnGamepadInputEnd?.Invoke();
		}
	}

	private void ResetRotateAxisInput()
	{
		InputDataComponent?.UpdateAxisInput(ERotateAxis.Yaw, 0f);
		InputDataComponent?.UpdateAxisInput(ERotateAxis.Pitch, 0f);
	}
}
