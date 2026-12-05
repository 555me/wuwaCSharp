using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrapDefenseConditionStepReward : ITrapDefenseConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrapDefenseConditionStepReward Instance;

	public override ETrapDefenseConditionStep Type => (ETrapDefenseConditionStep)Instance.Type;

	public static ITrapDefenseConditionStepReward Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrapDefenseConditionStepReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrapDefenseConditionStepReward
		{
			Instance = instance.Value
		};
	}
}
