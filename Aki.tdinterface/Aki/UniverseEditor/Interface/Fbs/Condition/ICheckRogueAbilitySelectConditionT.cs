namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckRogueAbilitySelectConditionT
{
	public ECondition Type { get; set; }

	public int BoardId { get; set; }

	public bool IsReceived { get; set; }

	public ICheckRogueAbilitySelectConditionT()
	{
		Type = ECondition.CompareVar;
		BoardId = 0;
		IsReceived = false;
	}
}
