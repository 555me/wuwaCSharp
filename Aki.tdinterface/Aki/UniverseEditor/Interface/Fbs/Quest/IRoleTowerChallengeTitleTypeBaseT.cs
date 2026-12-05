namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleTowerChallengeTitleTypeBaseT
{
	public ERoleTowerChallengeTitleType Type { get; set; }

	public IRoleTowerChallengeTitleTypeBaseT()
	{
		Type = ERoleTowerChallengeTitleType.KillProgress;
	}
}
