using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IKurotatoConditionStepUpgradeReward : IKurotatoConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IKurotatoConditionStepUpgradeReward Instance;

	public override EKurotatoConditionStep Type => (EKurotatoConditionStep)Instance.Type;

	public static IKurotatoConditionStepUpgradeReward Create(Aki.UniverseEditor.Interface.Fbs.Quest.IKurotatoConditionStepUpgradeReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IKurotatoConditionStepUpgradeReward
		{
			Instance = instance.Value
		};
	}
}
