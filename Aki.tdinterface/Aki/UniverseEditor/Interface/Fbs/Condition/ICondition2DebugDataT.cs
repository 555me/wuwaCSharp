namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICondition2DebugDataT
{
	public EConditionLogicType Type { get; set; }

	public IConditionGroupT Condition2Group { get; set; }

	public ICondition2DebugDataT()
	{
		Type = EConditionLogicType.BaseAccessQuest;
		Condition2Group = null;
	}
}
