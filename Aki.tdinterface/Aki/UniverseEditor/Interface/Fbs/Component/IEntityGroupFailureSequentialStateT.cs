using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityGroupFailureSequentialStateT
{
	public EEntityGroupFailureCondition Type { get; set; }

	public List<IEntityStateConditionT> Order { get; set; }

	public byte NullMask { get; set; }

	public IEntityGroupFailureSequentialStateT()
	{
		Type = EEntityGroupFailureCondition.SequentialState;
		Order = null;
		NullMask = 0;
	}
}
