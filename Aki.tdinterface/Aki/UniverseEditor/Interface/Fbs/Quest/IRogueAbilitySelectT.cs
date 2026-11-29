namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRogueAbilitySelectT
{
	public EShowUiType Type { get; set; }

	public ERogueAbilityType AbilityType { get; set; }

	public int BindId { get; set; }

	public IRogueAbilitySelectT()
	{
		Type = EShowUiType.All;
		AbilityType = ERogueAbilityType.None;
		BindId = 0;
	}
}
