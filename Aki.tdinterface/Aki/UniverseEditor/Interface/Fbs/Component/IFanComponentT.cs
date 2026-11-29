using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFanComponentT
{
	public bool Disabled { get; set; }

	public EFanGearType GearType { get; set; }

	public TFanInteractOptionUnion InteractType { get; set; }

	public IConditionGroupT Condition { get; set; }

	public string RotateActor { get; set; }

	public string OffsetActor { get; set; }

	public int CirclePerRound { get; set; }

	public int InitCircle { get; set; }

	public int TargetEntityId { get; set; }

	public IFanEffectConfigT EffectConfig { get; set; }

	public List<IFanStateEffectT> EffectByState { get; set; }

	public byte NullMask { get; set; }

	public IFanComponentT()
	{
		Disabled = false;
		GearType = EFanGearType.ReboundPlateGear;
		InteractType = null;
		Condition = null;
		RotateActor = null;
		OffsetActor = null;
		CirclePerRound = 0;
		InitCircle = 0;
		TargetEntityId = 0;
		EffectConfig = null;
		EffectByState = null;
		NullMask = 0;
	}
}
