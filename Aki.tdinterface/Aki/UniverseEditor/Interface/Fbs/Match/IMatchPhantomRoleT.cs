using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Match;

public class IMatchPhantomRoleT
{
	public EMatchRoleType Type { get; set; }

	public int Id { get; set; }

	public ECompare Compare { get; set; }

	public byte NullMask { get; set; }

	public IMatchPhantomRoleT()
	{
		Type = EMatchRoleType.Player;
		Id = 0;
		Compare = ECompare.Eq;
		NullMask = 0;
	}
}
