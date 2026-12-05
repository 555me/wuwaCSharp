namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleTowerChallengeTitleCurrentFloorT
{
	public ERoleTowerChallengeTitleType Type { get; set; }

	public IRoleTowerChallengeTitleCurrentFloorT()
	{
		Type = ERoleTowerChallengeTitleType.KillProgress;
	}
}
