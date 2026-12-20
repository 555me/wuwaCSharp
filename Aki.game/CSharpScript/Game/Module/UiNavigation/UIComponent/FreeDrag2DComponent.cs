using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation.UIComponent;

public class FreeDrag2DComponent(int hotKeyMapIndex) : HotKeyComponent(hotKeyMapIndex)
{
	private Func<bool>? StartedCallback;

	private Func<FreeDrag2DInput, bool>? UpdatedCallback;

	private Action? EndedCallback;

	private Action? CanceledCallback;

	private bool InputEnabled;

	private bool IsInputRegistered;

	private bool IsCleared;

	private bool IsInteracting;

	private bool WaitForCenter;

	private bool InputWasBlocked;

	private bool HorizontalSeenAfterBlock;

	private bool VerticalSeenAfterBlock;

	private float HorizontalValue;

	private float VerticalValue;

	private int LastInputFrame = -1;

	public void SetDataCallback(Func<bool>? onStarted, Func<FreeDrag2DInput, bool>? onUpdated, Action? onEnded, Action? onCanceled)
	{
		if (!IsCleared && !IsDestroyOrDestroying && (StartedCallback != onStarted || UpdatedCallback != onUpdated || EndedCallback != onEnded || CanceledCallback != onCanceled))
		{
			CancelInteraction();
			if (!IsCleared && !IsDestroyOrDestroying)
			{
				StartedCallback = onStarted;
				UpdatedCallback = onUpdated;
				EndedCallback = onEnded;
				CanceledCallback = onCanceled;
				ResetAxisState();
				RefreshListenerActive();
			}
		}
	}

	public void SetInputEnabled(bool enabled)
	{
		if (!IsCleared && !IsDestroyOrDestroying && InputEnabled != enabled)
		{
			InputEnabled = enabled;
			CancelInteraction();
			ResetAxisState();
			RefreshListenerActive();
		}
	}

	protected override void OnAddEventListener()
	{
		if (!IsInputRegistered && !IsCleared)
		{
			IsInputRegistered = true;
			ResetAxisState();
			InputDistributeController.Instance.BindAxis("UiMoveRight", OnAxisInput);
			InputDistributeController.Instance.BindAxis("UiMoveForward", OnAxisInput);
			EventSystem.Instance.Add<IReadOnlyList<InputDistributeTag>>(EEventName.OnInputDistributeTagChanged, OnInputDistributeTagChanged);
			RefreshListenerActive();
		}
	}

	protected override void OnRemoveEventListener()
	{
		if (IsInputRegistered)
		{
			IsInputRegistered = false;
			InputDistributeController.Instance.UnBindAxis("UiMoveRight", OnAxisInput);
			InputDistributeController.Instance.UnBindAxis("UiMoveForward", OnAxisInput);
			EventSystem.Instance.Remove<IReadOnlyList<InputDistributeTag>>(EEventName.OnInputDistributeTagChanged, OnInputDistributeTagChanged);
			CancelInteraction();
			RefreshListenerActive();
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		RefreshListenerActive();
	}

	protected override void OnRefreshByControllerChange()
	{
		CancelInteraction();
		ResetAxisState();
		RefreshListenerActive();
	}

	protected override void OnHotKeyActiveChanged(bool isActive)
	{
		CancelInteraction();
		ResetAxisState();
	}

	protected override void OnFinishInputAxis(string axisName)
	{
		CancelInteraction();
	}

	protected override void OnBeforeHide()
	{
		CancelInteraction();
	}

	protected override void OnBeforeDestroy()
	{
		ClearInput();
	}

	protected override void OnClear()
	{
		ClearInput();
	}

	protected override bool OnIsOccupancyFightInput()
	{
		return false;
	}

	private void RefreshListenerActive()
	{
		if (!IsCleared && !IsDestroyOrDestroying)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, IsInputRegistered && InputEnabled && UpdatedCallback != null);
		}
	}

	private void ResetAxisState()
	{
		HorizontalValue = InputDistributeModel.Instance.GetAxisValue("UiMoveRight");
		VerticalValue = InputDistributeModel.Instance.GetAxisValue("UiMoveForward");
		WaitForCenter = InputWasBlocked || HorizontalValue != 0f || VerticalValue != 0f;
	}

	private void OnAxisInput(string axisName, float value, InputIdentification inputIdentification)
	{
		if (IsInputRegistered)
		{
			if (!CanReceiveAxisInput())
			{
				CancelBlockedInput();
			}
			else
			{
				InputAxis(axisName, value);
			}
		}
	}

	private bool CanReceiveAxisInput()
	{
		if (InputDistributeModel.Instance.HasActionLimitSet())
		{
			if (InputDistributeModel.Instance.IsActionInLimitSet("UiMoveRight"))
			{
				return InputDistributeModel.Instance.IsActionInLimitSet("UiMoveForward");
			}
			return false;
		}
		if (InputDistributeController.Instance.IsAxisRespondable("UiMoveRight"))
		{
			return InputDistributeController.Instance.IsAxisRespondable("UiMoveForward");
		}
		return false;
	}

	private void OnInputDistributeTagChanged(IReadOnlyList<InputDistributeTag> tags)
	{
		if (!CanReceiveAxisInput())
		{
			CancelBlockedInput();
		}
	}

	private void CancelBlockedInput()
	{
		InputWasBlocked = true;
		HorizontalSeenAfterBlock = false;
		VerticalSeenAfterBlock = false;
		CancelInteraction();
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = axisName == "UiMoveRight";
		if (!flag && axisName != "UiMoveForward")
		{
			return;
		}
		if (!CanReceiveAxisInput())
		{
			CancelBlockedInput();
			return;
		}
		if (!IsInputRegistered || !InputEnabled || UpdatedCallback == null || IsDestroyOrDestroying || !float.IsFinite(value))
		{
			CancelInteraction();
			return;
		}
		value = Math.Clamp(value, -1f, 1f);
		if (flag)
		{
			HorizontalValue = value;
		}
		else
		{
			VerticalValue = value;
		}
		bool flag2 = HorizontalValue == 0f && VerticalValue == 0f;
		if (WaitForCenter)
		{
			if (InputWasBlocked)
			{
				HorizontalSeenAfterBlock |= flag;
				VerticalSeenAfterBlock |= !flag;
				flag2 = flag2 && HorizontalSeenAfterBlock && VerticalSeenAfterBlock;
			}
			WaitForCenter = !flag2;
			if (flag2)
			{
				InputWasBlocked = false;
			}
			return;
		}
		if (flag2)
		{
			FinishInteraction(EndedCallback);
			return;
		}
		int frame = Time.Instance.Frame;
		float deltaTimeSeconds = Time.Instance.DeltaTimeSeconds;
		if (LastInputFrame != frame && float.IsFinite(deltaTimeSeconds) && !(deltaTimeSeconds <= 0f))
		{
			LastInputFrame = frame;
			float val = MathF.Sqrt(HorizontalValue * HorizontalValue + VerticalValue * VerticalValue);
			float num = Math.Max(1f, val);
			FreeDrag2DInput input = new FreeDrag2DInput
			{
				Value = new FVector2D(HorizontalValue / num, VerticalValue / num),
				DeltaSeconds = deltaTimeSeconds
			};
			DispatchInput(input);
		}
	}

	private void DispatchInput(FreeDrag2DInput input)
	{
		string item = "StartedCallback";
		try
		{
			if (!IsInteracting)
			{
				IsInteracting = true;
				if (StartedCallback != null && !StartedCallback())
				{
					CancelInteraction();
					return;
				}
			}
			if (!IsInteracting || !InputEnabled || !IsInputRegistered || UpdatedCallback == null || IsCleared || IsDestroyOrDestroying)
			{
				CancelInteraction();
				return;
			}
			item = "UpdatedCallback";
			if (!UpdatedCallback(input))
			{
				CancelInteraction();
			}
		}
		catch (Exception item2)
		{
			InputEnabled = false;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("HotKeyMapId", HotKeyMapIndex);
			buffer[1] = ("Callback", item);
			buffer[2] = ("Exception", item2);
			instance.Error((ELogModule)153, (ELogAuthor)118, "[DispatchInput] 二维拖拽业务回调异常，禁用当前输入", (ReadOnlySpan<(string, object)>)buffer);
			CancelInteraction();
		}
	}

	private void FinishInteraction(Action? callback)
	{
		if (!IsInteracting)
		{
			return;
		}
		IsInteracting = false;
		try
		{
			callback?.Invoke();
		}
		catch (Exception item)
		{
			InputEnabled = false;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("HotKeyMapId", HotKeyMapIndex);
			buffer[1] = ("Exception", item);
			instance.Error((ELogModule)153, (ELogAuthor)118, "[FinishInteraction] 二维拖拽结束回调异常，禁用当前输入", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void CancelInteraction()
	{
		WaitForCenter = true;
		FinishInteraction(CanceledCallback);
	}

	private void ClearInput()
	{
		if (!IsCleared)
		{
			IsCleared = true;
			InputEnabled = false;
			OnRemoveEventListener();
			CancelInteraction();
			StartedCallback = null;
			UpdatedCallback = null;
			EndedCallback = null;
			CanceledCallback = null;
			HorizontalValue = 0f;
			VerticalValue = 0f;
			LastInputFrame = -1;
			InputWasBlocked = false;
			HorizontalSeenAfterBlock = false;
			VerticalSeenAfterBlock = false;
		}
	}
}
