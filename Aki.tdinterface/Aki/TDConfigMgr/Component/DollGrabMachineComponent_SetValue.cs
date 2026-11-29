using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class DollGrabMachineComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public EDollGrabShowcaseBelongType BelongType;

	public float TimeLimit;

	public float? PlayCost;

	public List<IDollGrabItem> Items;

	public IDollGrabInfiniteModeData? InfiniteModeData;

	public string? AkEvent;
}
