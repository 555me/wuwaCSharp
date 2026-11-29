using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsTargetHoldElementalBoxT
{
	public ECondition Type { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public bool IsHolding { get; set; }

	public EElementalType TargetElementalType { get; set; }

	public int ElementalBoxId { get; set; }

	public byte NullMask { get; set; }

	public ICheckIsTargetHoldElementalBoxT()
	{
		Type = ECondition.CompareVar;
		Target = null;
		IsHolding = false;
		TargetElementalType = EElementalType.Fire;
		ElementalBoxId = 0;
		NullMask = 0;
	}
}
