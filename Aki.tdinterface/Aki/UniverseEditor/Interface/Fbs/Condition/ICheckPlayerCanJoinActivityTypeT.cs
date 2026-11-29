namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerCanJoinActivityTypeT
{
	public ECheckPlayerCanJoinActivityType Type { get; set; }

	public bool CanJoin { get; set; }

	public ICheckPlayerCanJoinActivityTypeT()
	{
		Type = ECheckPlayerCanJoinActivityType.Rogue;
		CanJoin = false;
	}
}
