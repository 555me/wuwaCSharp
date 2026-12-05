using System;
using CSharpScript.Game.Common.Event;

public class TDFollowShootAimHandle : HudUnitHandleBase
{
	private TDFollowShootAimUnit? AimUnit;

	protected override void OnInitialize()
	{
		base.OnInitialize();
	}

	protected override void OnDestroyed()
	{
		DestroyCameraAimUnit();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<bool>(EEventName.SetTDFollowShootAimVisible, OnSetAimVisible);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<bool>(EEventName.SetTDFollowShootAimVisible, OnSetAimVisible);
	}

	private void OnSetAimVisible(bool bVisible)
	{
		if (bVisible && AimUnit == null)
		{
			NewCameraAimUnit();
		}
		else if (AimUnit != null)
		{
			AimUnit.SetVisible(bVisible);
		}
	}

	private void NewCameraAimUnit()
	{
		NewHudUnitWithReturn(typeof(TDFollowShootAimUnit), "TrapDefenseFollowAim", out AimUnit, true, (Action<TDFollowShootAimUnit>?)null, false);
		AimUnit.SetVisible(bVisible: true);
	}

	private void DestroyCameraAimUnit()
	{
		if (AimUnit != null)
		{
			DestroyHudUnit(AimUnit);
			AimUnit = null;
		}
	}
}
