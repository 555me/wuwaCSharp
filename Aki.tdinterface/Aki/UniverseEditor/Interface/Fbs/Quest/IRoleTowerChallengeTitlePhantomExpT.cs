namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleTowerChallengeTitlePhantomExpT
{
	public ERoleTowerChallengeTitleType Type { get; set; }

	public IRoleTowerChallengeTitlePhantomExpT()
	{
		Type = ERoleTowerChallengeTitleType.KillProgress;
	}
}
