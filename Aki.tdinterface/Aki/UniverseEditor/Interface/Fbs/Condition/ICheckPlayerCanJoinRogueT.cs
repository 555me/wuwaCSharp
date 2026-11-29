namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerCanJoinRogueT
{
	public ECheckPlayerCanJoinActivityType Type { get; set; }

	public bool CanJoin { get; set; }

	public ERogueThemeType RogueType { get; set; }

	public ICheckPlayerCanJoinRogueT()
	{
		Type = ECheckPlayerCanJoinActivityType.Rogue;
		CanJoin = false;
		RogueType = ERogueThemeType.ZhongQu;
	}
}
