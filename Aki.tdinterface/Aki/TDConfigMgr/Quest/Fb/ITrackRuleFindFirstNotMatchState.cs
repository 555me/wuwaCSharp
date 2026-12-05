using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrackRuleFindFirstNotMatchState : ITrackRuleTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrackRuleFindFirstNotMatchState Instance;

	public override ETrackRuleType Type => (ETrackRuleType)Instance.Type;

	public virtual string State => Instance.State;

	public static ITrackRuleFindFirstNotMatchState Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrackRuleFindFirstNotMatchState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrackRuleFindFirstNotMatchState
		{
			Instance = instance.Value
		};
	}
}
