using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IKurotatoConditionStepChestReward : IKurotatoConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IKurotatoConditionStepChestReward Instance;

	public override EKurotatoConditionStep Type => (EKurotatoConditionStep)Instance.Type;

	public static IKurotatoConditionStepChestReward Create(Aki.UniverseEditor.Interface.Fbs.Quest.IKurotatoConditionStepChestReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IKurotatoConditionStepChestReward
		{
			Instance = instance.Value
		};
	}
}
