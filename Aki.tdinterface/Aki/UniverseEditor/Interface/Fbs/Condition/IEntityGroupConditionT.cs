using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IEntityGroupConditionT
{
	public int Count { get; set; }

	public ECompare Compare { get; set; }

	public List<IEntityEventConditionT> Conditions { get; set; }

	public byte NullMask { get; set; }

	public IEntityGroupConditionT()
	{
		Count = 0;
		Compare = ECompare.Eq;
		Conditions = null;
		NullMask = 0;
	}
}
