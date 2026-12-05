using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IConditionSelectorBtNodeSlotT
{
	public IConditionGroupT Condition { get; set; }

	public TBtNodeUnion Node { get; set; }

	public IPerformanceSettingT PerformanceSetting { get; set; }

	public IConditionSelectorBtNodeSlotT()
	{
		Condition = null;
		Node = null;
		PerformanceSetting = null;
	}
}
