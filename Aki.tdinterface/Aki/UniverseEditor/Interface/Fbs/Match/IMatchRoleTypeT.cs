namespace Aki.UniverseEditor.Interface.Fbs.Match;

public class IMatchRoleTypeT
{
	public EMatchRoleType Type { get; set; }

	public IMatchRoleTypeT()
	{
		Type = EMatchRoleType.Player;
	}
}
