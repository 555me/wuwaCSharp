namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ITargetPlayT
{
	public ETargetType Type { get; set; }

	public ITargetPlayT()
	{
		Type = ETargetType.Player;
	}
}
