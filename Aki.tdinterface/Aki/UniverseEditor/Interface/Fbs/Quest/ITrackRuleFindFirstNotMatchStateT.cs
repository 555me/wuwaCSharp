namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackRuleFindFirstNotMatchStateT
{
	public ETrackRuleType Type { get; set; }

	public string State { get; set; }

	public ITrackRuleFindFirstNotMatchStateT()
	{
		Type = ETrackRuleType.FindLastMatchState;
		State = null;
	}
}
