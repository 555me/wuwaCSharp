using System.Collections.Generic;

public static class BuffTypesHelper
{
	[StaticVariableRuleIgnore]
	public static readonly HashSet<EBuffActionType> actionTagRemove = new HashSet<EBuffActionType>
	{
		EBuffActionType.RemoveBuffWhenInstigatorHasEveryTag,
		EBuffActionType.RemoveBuffWhenInstigatorHasSomeTag,
		EBuffActionType.RemoveBuffWhenInstigatorNotHasEveryTag,
		EBuffActionType.RemoveBuffWhenInstigatorNotHasSomeTag,
		EBuffActionType.RemoveBuffWhenVictimHasEveryTag,
		EBuffActionType.RemoveBuffWhenVictimHasSomeTag,
		EBuffActionType.RemoveBuffWhenVictimNotHasEveryTag,
		EBuffActionType.RemoveBuffWhenVictimNotHasSomeTag
	};
}
