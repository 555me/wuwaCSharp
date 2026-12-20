using System;
using Aki.Game.Module.VehicleSystem;
using CSharpScript.Game.Common.Event;

namespace Aki.Game.RedDot.RedDots.VehicleSystem;

public class RedDotFunctionVehicle : RedDotVehicleBase
{
	protected override void AddCheckEvent()
	{
		base.AddCheckEvent();
		EventSystem.Instance.Add(EEventName.VehicleRedDotChanged, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		base.RemoveCheckEvent();
		EventSystem.Instance.Remove(EEventName.VehicleRedDotChanged, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return VehicleSystemModel.Instance.HasAnyVehicleRedDot();
	}

	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.BattleViewMenu;
	}

	protected override void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		if (VehicleSystemModel.Instance.IsVehicleRelevantFunction(functionType))
		{
			EventCheck();
		}
	}
}
