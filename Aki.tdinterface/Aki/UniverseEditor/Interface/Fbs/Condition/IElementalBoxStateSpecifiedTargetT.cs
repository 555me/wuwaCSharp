namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IElementalBoxStateSpecifiedTargetT
{
	public EElementalBoxStateTargetType Type { get; set; }

	public int ElementalBoxId { get; set; }

	public string State { get; set; }

	public IElementalBoxStateSpecifiedTargetT()
	{
		Type = EElementalBoxStateTargetType.Player;
		ElementalBoxId = 0;
		State = null;
	}
}
