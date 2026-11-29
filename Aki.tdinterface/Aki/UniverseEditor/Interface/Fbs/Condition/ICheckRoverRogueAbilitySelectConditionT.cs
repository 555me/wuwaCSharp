namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckRoverRogueAbilitySelectConditionT
{
	public ECondition Type { get; set; }

	public ERoverRogueAbilitySelectType SelectType { get; set; }

	public bool IsReceived { get; set; }

	public ICheckRoverRogueAbilitySelectConditionT()
	{
		Type = ECondition.CompareVar;
		SelectType = ERoverRogueAbilitySelectType.Shop;
		IsReceived = false;
	}
}
