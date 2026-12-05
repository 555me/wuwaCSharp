using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISurvivorsRougeConditionStepChestReward : ISurvivorsRougeConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISurvivorsRougeConditionStepChestReward Instance;

	public override ESurvivorsRougeConditionStep Type => (ESurvivorsRougeConditionStep)Instance.Type;

	public static ISurvivorsRougeConditionStepChestReward Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISurvivorsRougeConditionStepChestReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepChestReward
		{
			Instance = instance.Value
		};
	}
}
