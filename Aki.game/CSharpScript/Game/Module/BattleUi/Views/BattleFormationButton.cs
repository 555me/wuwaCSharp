using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleFormationButton : BattleEntranceButton
{
	private enum EChildType
	{
		Button,
		RedDotItem,
		IconSprite
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUISprite)));
	}

	protected void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnEnterVehicleRideSharing, (Delegate)new Action<VehiclePassengerInfo>(OnEnterVehicleRideSharing));
		EventSystem.Instance.Add(EEventName.OnLeaveVehicleRideSharing, (Delegate)new Action<VehiclePassengerInfo>(OnLeaveVehicleRideSharing));
	}

	protected void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnEnterVehicleRideSharing, (Delegate)new Action<VehiclePassengerInfo>(OnEnterVehicleRideSharing));
		EventSystem.Instance.Remove(EEventName.OnLeaveVehicleRideSharing, (Delegate)new Action<VehiclePassengerInfo>(OnLeaveVehicleRideSharing));
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		AddEvents();
	}

	public override void Reset()
	{
		RemoveEvents();
		base.Reset();
	}

	private void OnEnterVehicleRideSharing(VehiclePassengerInfo info)
	{
	}

	private void OnLeaveVehicleRideSharing(VehiclePassengerInfo info)
	{
	}
}
