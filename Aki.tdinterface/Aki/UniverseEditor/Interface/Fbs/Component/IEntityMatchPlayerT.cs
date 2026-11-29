using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityMatchPlayerT
{
	public EEntityMatchType Type { get; set; }

	public List<TMatchRoleOptionUnion> MatchRoleOption { get; set; }

	public bool ChangeRoleTrigger { get; set; }

	public byte NullMask { get; set; }

	public IEntityMatchPlayerT()
	{
		Type = EEntityMatchType.Player;
		MatchRoleOption = null;
		ChangeRoleTrigger = false;
		NullMask = 0;
	}
}
