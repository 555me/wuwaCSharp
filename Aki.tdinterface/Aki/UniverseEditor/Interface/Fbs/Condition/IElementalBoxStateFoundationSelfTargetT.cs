namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IElementalBoxStateFoundationSelfTargetT
{
	public EElementalBoxStateTargetType Type { get; set; }

	public string State { get; set; }

	public IElementalBoxStateFoundationSelfTargetT()
	{
		Type = EElementalBoxStateTargetType.Player;
		State = null;
	}
}
