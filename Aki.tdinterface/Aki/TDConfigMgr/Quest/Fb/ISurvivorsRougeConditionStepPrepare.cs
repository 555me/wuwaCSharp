using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISurvivorsRougeConditionStepPrepare : ISurvivorsRougeConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISurvivorsRougeConditionStepPrepare Instance;

	public override ESurvivorsRougeConditionStep Type => (ESurvivorsRougeConditionStep)Instance.Type;

	public static ISurvivorsRougeConditionStepPrepare Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISurvivorsRougeConditionStepPrepare? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepPrepare
		{
			Instance = instance.Value
		};
	}
}
