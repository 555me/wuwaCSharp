using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PinballBattleTipsBase(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private const int PINBALL_DEFAULT_TIPS_DURATION = 2000;

	private TimerHandle? CloseTimerHandle;

	private int CloseTime = 2000;

	private Action? CloseCallback;

	private bool AddMask;

	private bool MoveToBehind;

	protected override void OnStart()
	{
		IPinballBattleTipsBaseParam pinballBattleTipsBaseParam = OpenParam as IPinballBattleTipsBaseParam;
		MoveToBehind = pinballBattleTipsBaseParam?.MoveToBehind == true;
		UUIItem val = PinballModel.Instance?.GetBattleCenterRootItem();
		if (val != null)
		{
			SetParentUiItem(val);
			if (MoveToBehind)
			{
				UUIItem? rootItem = GetRootItem();
				if (rootItem != null)
				{
					rootItem.SetAsFirstHierarchy();
				}
			}
		}
		CloseCallback = pinballBattleTipsBaseParam?.CloseCallback;
		AddMask = pinballBattleTipsBaseParam?.AddMask == true;
		if (AddMask)
		{
			TrySetMaskActive(active: true);
		}
		CloseTime = pinballBattleTipsBaseParam?.CloseTime ?? 2000;
		AddCloseTimer();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveCloseTimer();
		CloseCallback?.Invoke();
		if (AddMask)
		{
			TrySetMaskActive(active: false);
		}
	}

	private void AddCloseTimer()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		if (CloseTimerHandle == null)
		{
			CloseTimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				CloseMe();
				CloseTimerHandle = null;
			}), (float)CloseTime, (Stat)null, (string)null, true, 1f);
		}
	}

	private void RemoveCloseTimer()
	{
		if (CloseTimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(CloseTimerHandle);
			CloseTimerHandle = null;
		}
	}

	public void ResetCloseTimer()
	{
		RemoveCloseTimer();
		AddCloseTimer();
	}

	private void TrySetMaskActive(bool active)
	{
		(UiManager.Instance.GetViewByName(EUiViewName.CommonGameMainView) as CommonGameMainView)?.SetMaskItemActive(active);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.PinballBattlePauseView && CloseTimerHandle != null && !CloseTimerHandle.IsPause())
		{
			CloseTimerHandle.Pause();
		}
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.PinballBattlePauseView && CloseTimerHandle != null && CloseTimerHandle.IsPause())
		{
			CloseTimerHandle.Resume();
		}
	}
}
