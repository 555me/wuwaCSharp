namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleTowerChallengeTitleKillProgressT
{
	public ERoleTowerChallengeTitleType Type { get; set; }

	public IRoleTowerChallengeTitleKillProgressT()
	{
		Type = ERoleTowerChallengeTitleType.KillProgress;
	}
}
