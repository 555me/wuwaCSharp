using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.Ui;

public class ViewHotKeyHandle
{
	public int? ConfigId;

	public string? ActionName;

	public readonly EOpenAndCloseViewInputControllerType InputControllerType;

	protected readonly EUiViewName? DefaultViewName;

	public string[] ViewParam = Array.Empty<string>();

	public bool IsPressTrigger = true;

	public int PressStartTime;

	public int PressTriggerTime;

	public bool IsReleaseTrigger;

	public int ReleaseInvalidTime;

	public bool IsPressClose;

	public bool IsReleaseClose;

	private Action? OpenViewCallback;

	private Action? CloseViewCallback;

	private Func<bool>? IsAllowOpenViewByShortcutKey;

	private Func<bool>? IsAllowCloseViewByShortcutKey;

	private readonly Func<string, InputDistributeDefine.EActionType, bool>? IsLockShortcutKey;

	private TimerHandle? PressTriggerTimer;

	private double PressTimeStamp;

	public virtual EUiViewName? ViewName => DefaultViewName;

	public ViewHotKeyHandle(IOpenAndCloseViewHotKey parameters)
	{
		ConfigId = parameters.ConfigId;
		ActionName = parameters.ActionName;
		InputControllerType = parameters.InputControllerType;
		DefaultViewName = parameters.ViewName;
		ViewParam = parameters.ViewParam;
		IsPressTrigger = parameters.IsPressTrigger;
		PressStartTime = parameters.PressStartTime;
		PressTriggerTime = parameters.PressTriggerTime;
		IsReleaseTrigger = parameters.IsReleaseTrigger;
		ReleaseInvalidTime = parameters.ReleaseInvalidTime;
		IsPressClose = parameters.IsPressClose;
		IsReleaseClose = parameters.IsReleaseClose;
		OpenViewCallback = parameters.OpenViewCallback;
		CloseViewCallback = parameters.CloseViewCallback;
		IsAllowOpenViewByShortcutKey = parameters.IsAllowOpenViewByShortcutKey;
		IsAllowCloseViewByShortcutKey = parameters.IsAllowCloseViewByShortcutKey;
		IsLockShortcutKey = parameters.IsLockShortcutKey;
	}

	public void Destroy()
	{
		UnBind();
		RemovePressTriggerTimer();
		OpenViewCallback = null;
		CloseViewCallback = null;
		IsAllowOpenViewByShortcutKey = null;
		IsAllowCloseViewByShortcutKey = null;
	}

	public virtual void Bind()
	{
		InputDistributeController.Instance.BindAction(ActionName, OnInputAction);
	}

	protected virtual void UnBind()
	{
		InputDistributeController.Instance.UnBindAction(ActionName, OnInputAction);
	}

	protected void OnInputAction(string name, InputDistributeDefine.EActionType value, InputIdentification inputIdentification)
	{
		if (!CheckInputControllerType())
		{
			return;
		}
		Func<string, InputDistributeDefine.EActionType, bool>? isLockShortcutKey = IsLockShortcutKey;
		if (isLockShortcutKey == null || !isLockShortcutKey(name, value))
		{
			switch (value)
			{
			case InputDistributeDefine.EActionType.Press:
				Press();
				break;
			case InputDistributeDefine.EActionType.Release:
				Release();
				break;
			}
		}
	}

	private bool CheckInputControllerType()
	{
		return InputControllerType switch
		{
			EOpenAndCloseViewInputControllerType.Common => true, 
			EOpenAndCloseViewInputControllerType.Keyboard => Info.Instance.IsInKeyBoard(), 
			EOpenAndCloseViewInputControllerType.Gamepad => Info.Instance.IsInGamepad(), 
			_ => false, 
		};
	}

	public void BindOpenViewCallback(Action callback)
	{
		OpenViewCallback = callback;
	}

	public void BindCloseViewCallback(Action callback)
	{
		CloseViewCallback = callback;
	}

	public void Press()
	{
		if (!ViewName.HasValue)
		{
			return;
		}
		EUiViewName? viewName = ViewName;
		if (!StringUtils.IsBlank(viewName.HasValue ? ((string)viewName.GetValueOrDefault()) : null))
		{
			PressTimeStamp = Time.Instance.WorldTime;
			if (IsPressTrigger)
			{
				TryPressOpenView();
			}
			if (IsPressClose)
			{
				TryCloseView();
			}
		}
	}

	public void Release()
	{
		RemovePressTriggerTimer();
		if (IsReleaseTrigger)
		{
			double worldTime = Time.Instance.WorldTime;
			if (ReleaseInvalidTime <= 0 || worldTime - PressTimeStamp <= (double)ReleaseInvalidTime)
			{
				TryOpenView();
			}
		}
		if (IsReleaseClose)
		{
			TryCloseView();
		}
	}

	private bool TryPressOpenView()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		if (PressTriggerTime <= 0)
		{
			return TryOpenView();
		}
		RemovePressTriggerTimer();
		PressTriggerTimer = TimerSystem.Instance.Delay((TTimerAction)OnPressTriggerTimeFinished, (float)PressTriggerTime, (Stat)null, (string)null, true, 1f);
		return false;
	}

	private void OnPressTriggerTimeFinished(float delta)
	{
		RemovePressTriggerTimer();
		TryOpenView();
	}

	private void RemovePressTriggerTimer()
	{
		if (PressTriggerTimer != null && TimerSystem.Instance.Has(PressTriggerTimer))
		{
			TimerSystem.Instance.Remove(PressTriggerTimer);
		}
		PressTriggerTimer = null;
	}

	private bool TryOpenView()
	{
		if (UiManager.Instance.IsViewOpen(ViewName.Value))
		{
			return false;
		}
		if (LoadingModel.Instance.IsLoading)
		{
			return false;
		}
		if (CheckHasInputLimit())
		{
			return false;
		}
		if (IsAllowOpenViewByShortcutKey != null && !IsAllowOpenViewByShortcutKey())
		{
			return false;
		}
		if (!SpecialConditionCheck())
		{
			Log.Instance.Info((ELogModule)127, (ELogAuthor)28, "特殊情况，不处理分发，在别的模块处理", default(ReadOnlySpan<(string, object)>));
			return true;
		}
		if (!IsAllowOpenView())
		{
			return false;
		}
		OpenView();
		return true;
	}

	private bool TryCloseView()
	{
		if (!UiManager.Instance.IsViewOpen(ViewName.Value))
		{
			return false;
		}
		if (!UiManager.Instance.IsViewShow(ViewName.Value))
		{
			return false;
		}
		if (LoadingModel.Instance.IsLoading)
		{
			return false;
		}
		if (IsAllowCloseViewByShortcutKey != null && !IsAllowCloseViewByShortcutKey())
		{
			return false;
		}
		CloseView();
		return true;
	}

	private void OpenView()
	{
		if (!ViewName.HasValue)
		{
			return;
		}
		EUiViewName? viewName = ViewName;
		if (!StringUtils.IsBlank(viewName.HasValue ? ((string)viewName.GetValueOrDefault()) : null))
		{
			if (OpenViewCallback != null)
			{
				OpenViewCallback();
			}
			else
			{
				OnOpenViewImplement();
			}
		}
	}

	private void CloseView()
	{
		if (!ViewName.HasValue)
		{
			return;
		}
		EUiViewName? viewName = ViewName;
		if (!StringUtils.IsBlank(viewName.HasValue ? ((string)viewName.GetValueOrDefault()) : null))
		{
			if (CloseViewCallback != null)
			{
				CloseViewCallback();
			}
			else
			{
				UiManager.Instance.CloseView(ViewName.Value);
			}
		}
	}

	private bool IsAllowOpenView()
	{
		HashSet<EUiViewName> hashSet = InputDistributeModel.Instance?.GetNotAllowFightInputViewNameSet();
		if (hashSet == null || hashSet.Count == 0)
		{
			return true;
		}
		if (hashSet.Contains(ViewName.Value))
		{
			return true;
		}
		return false;
	}

	protected virtual bool CheckHasInputLimit()
	{
		return LevelEventLockInputState.Instance.InputLimitView.Contains(ViewName.Value);
	}

	protected virtual bool SpecialConditionCheck()
	{
		return true;
	}

	protected virtual void OnOpenViewImplement()
	{
		UiManager.Instance.OpenView(ViewName.Value, (ViewParam.Length != 0) ? ViewParam : null);
	}
}
