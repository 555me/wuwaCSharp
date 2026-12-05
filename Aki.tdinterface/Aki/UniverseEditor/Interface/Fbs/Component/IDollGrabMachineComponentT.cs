using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDollGrabMachineComponentT
{
	public bool Disabled { get; set; }

	public EDollGrabShowcaseBelongType BelongType { get; set; }

	public float TimeLimit { get; set; }

	public float PlayCost { get; set; }

	public List<IDollGrabItemT> Items { get; set; }

	public IDollGrabInfiniteModeDataT InfiniteModeData { get; set; }

	public string AkEvent { get; set; }

	public byte NullMask { get; set; }

	public IDollGrabMachineComponentT()
	{
		Disabled = false;
		BelongType = EDollGrabShowcaseBelongType.LandOfXuanfang;
		TimeLimit = 0f;
		PlayCost = 0f;
		Items = null;
		InfiniteModeData = null;
		AkEvent = null;
		NullMask = 0;
	}
}
