using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IItemConditionT
{
	public EAccessQuestCondition Type { get; set; }

	public List<IItemConfigT> Items { get; set; }

	public IItemConditionT()
	{
		Type = EAccessQuestCondition.ExploreLevel;
		Items = null;
	}
}
