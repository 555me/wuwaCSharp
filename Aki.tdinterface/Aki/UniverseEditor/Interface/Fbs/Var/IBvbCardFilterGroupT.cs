using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbCardFilterGroupT
{
	public EVarConditionType GroupType { get; set; }

	public List<IBvbCardFilterBase_UnionUnion> Conditions { get; set; }

	public IBvbCardFilterGroupT()
	{
		GroupType = EVarConditionType.All;
		Conditions = null;
	}
}
