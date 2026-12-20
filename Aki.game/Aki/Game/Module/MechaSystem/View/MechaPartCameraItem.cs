using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View;

public class MechaPartCameraItem : UiPanelBase
{
	private enum EComponent
	{
		Button,
		CloseUpPnl,
		OverviewPnl
	}

	private bool IsOverview;

	private bool CanSwitch = true;

	private Action<bool>? SwitchCallback;

	private Action? BlockedCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickSwitch)) };
	}

	protected override void OnBeforeDestroy()
	{
		SwitchCallback = null;
		BlockedCallback = null;
	}

	public void SetSwitchCallback(Action<bool> callback)
	{
		SwitchCallback = callback;
	}

	public void SetBlockedCallback(Action callback)
	{
		BlockedCallback = callback;
	}

	public void SetSwitchGate(bool canSwitch)
	{
		CanSwitch = canSwitch;
	}

	public void SetOverview(bool isOverview)
	{
		IsOverview = isOverview;
		RefreshPnlVisible();
	}

	public void ResetState()
	{
		IsOverview = false;
		RefreshPnlVisible();
	}

	public bool IsOverviewCamera()
	{
		return IsOverview;
	}

	private void OnClickSwitch()
	{
		if (!CanSwitch)
		{
			BlockedCallback?.Invoke();
			return;
		}
		IsOverview = !IsOverview;
		RefreshPnlVisible();
		SwitchCallback?.Invoke(IsOverview);
	}

	private void RefreshPnlVisible()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!IsOverview);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(IsOverview);
		}
	}
}
