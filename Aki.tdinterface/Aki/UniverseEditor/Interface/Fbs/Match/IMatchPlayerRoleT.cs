namespace Aki.UniverseEditor.Interface.Fbs.Match;

public class IMatchPlayerRoleT
{
	public EMatchRoleType Type { get; set; }

	public bool MatchPhantomSkill { get; set; }

	public byte NullMask { get; set; }

	public IMatchPlayerRoleT()
	{
		Type = EMatchRoleType.Player;
		MatchPhantomSkill = false;
		NullMask = 0;
	}
}
