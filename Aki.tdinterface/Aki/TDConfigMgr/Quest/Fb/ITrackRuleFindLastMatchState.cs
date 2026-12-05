using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrackRuleFindLastMatchState : ITrackRuleTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrackRuleFindLastMatchState Instance;

	public override ETrackRuleType Type => (ETrackRuleType)Instance.Type;

	public virtual string State => Instance.State;

	public static ITrackRuleFindLastMatchState Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrackRuleFindLastMatchState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrackRuleFindLastMatchState
		{
			Instance = instance.Value
		};
	}
}
