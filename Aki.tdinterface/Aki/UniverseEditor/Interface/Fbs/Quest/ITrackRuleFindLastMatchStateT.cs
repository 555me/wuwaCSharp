namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackRuleFindLastMatchStateT
{
	public ETrackRuleType Type { get; set; }

	public string State { get; set; }

	public ITrackRuleFindLastMatchStateT()
	{
		Type = ETrackRuleType.FindLastMatchState;
		State = null;
	}
}
