namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IElementalBoxStatePlayerTargetT
{
	public EElementalBoxStateTargetType Type { get; set; }

	public string State { get; set; }

	public IElementalBoxStatePlayerTargetT()
	{
		Type = EElementalBoxStateTargetType.Player;
		State = null;
	}
}
