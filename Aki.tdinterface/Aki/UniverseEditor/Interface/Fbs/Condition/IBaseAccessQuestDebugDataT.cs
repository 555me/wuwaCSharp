namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IBaseAccessQuestDebugDataT
{
	public EConditionLogicType Type { get; set; }

	public IAccessQuestConditionT BaseAccessQuestConditionGroup { get; set; }

	public IBaseAccessQuestDebugDataT()
	{
		Type = EConditionLogicType.BaseAccessQuest;
		BaseAccessQuestConditionGroup = null;
	}
}
