namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IElementalBoxStateFoundationTargetT
{
	public EElementalBoxStateTargetType Type { get; set; }

	public int EntityId { get; set; }

	public string State { get; set; }

	public IElementalBoxStateFoundationTargetT()
	{
		Type = EElementalBoxStateTargetType.Player;
		EntityId = 0;
		State = null;
	}
}
