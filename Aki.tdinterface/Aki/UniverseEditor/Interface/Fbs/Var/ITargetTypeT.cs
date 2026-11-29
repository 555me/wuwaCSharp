namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ITargetTypeT
{
	public ETargetType Type { get; set; }

	public ITargetTypeT()
	{
		Type = ETargetType.Player;
	}
}
