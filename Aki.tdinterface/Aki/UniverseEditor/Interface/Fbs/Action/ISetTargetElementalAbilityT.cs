using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetTargetElementalAbilityT
{
	public TTargetEntityUnion Target { get; set; }

	public EElementalType ElementalType { get; set; }

	public EElementalOpType OpType { get; set; }

	public int Priority { get; set; }

	public ISetTargetElementalAbilityT()
	{
		Target = null;
		ElementalType = EElementalType.Fire;
		OpType = EElementalOpType.Grant;
		Priority = 0;
	}
}
