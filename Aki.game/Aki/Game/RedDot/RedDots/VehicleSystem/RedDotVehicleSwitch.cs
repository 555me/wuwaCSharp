using System;
using Aki.Game.Module.VehicleSystem;
using CSharpScript.Game.Common.Event;

namespace Aki.Game.RedDot.RedDots.VehicleSystem;

public class RedDotVehicleSwitch : RedDotVehicleBase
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
		return VehicleSystemModel.Instance.HasOtherVehicleRedDot(uId);
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		if (VehicleSystemModel.Instance.IsVehicleFunction((int)functionType))
		{
			EventCheck();
		}
	}
}
