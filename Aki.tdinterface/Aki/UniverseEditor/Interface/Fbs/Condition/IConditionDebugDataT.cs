namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IConditionDebugDataT
{
	public EConditionLogicType Type { get; set; }

	public IConditionDebugDataT()
	{
		Type = EConditionLogicType.BaseAccessQuest;
	}
}
