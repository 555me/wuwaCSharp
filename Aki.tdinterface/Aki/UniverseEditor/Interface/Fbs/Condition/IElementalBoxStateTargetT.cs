namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IElementalBoxStateTargetT
{
	public EElementalBoxStateTargetType Type { get; set; }

	public IElementalBoxStateTargetT()
	{
		Type = EElementalBoxStateTargetType.Player;
	}
}
