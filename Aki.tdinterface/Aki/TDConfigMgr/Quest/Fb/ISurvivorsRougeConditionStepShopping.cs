using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISurvivorsRougeConditionStepShopping : ISurvivorsRougeConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISurvivorsRougeConditionStepShopping Instance;

	public override ESurvivorsRougeConditionStep Type => (ESurvivorsRougeConditionStep)Instance.Type;

	public static ISurvivorsRougeConditionStepShopping Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISurvivorsRougeConditionStepShopping? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepShopping
		{
			Instance = instance.Value
		};
	}
}
