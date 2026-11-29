namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackRuleTypeBaseT
{
	public ETrackRuleType Type { get; set; }

	public ITrackRuleTypeBaseT()
	{
		Type = ETrackRuleType.FindLastMatchState;
	}
}
