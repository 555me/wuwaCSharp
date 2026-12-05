using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Match;

public class IMatchAssistCharacterRoleT
{
	public EMatchRoleType Type { get; set; }

	public List<int> Characters { get; set; }

	public IMatchAssistCharacterRoleT()
	{
		Type = EMatchRoleType.Player;
		Characters = null;
	}
}
