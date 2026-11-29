using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISurvivorsRougeConditionStepEnd : ISurvivorsRougeConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISurvivorsRougeConditionStepEnd Instance;

	public override ESurvivorsRougeConditionStep Type => (ESurvivorsRougeConditionStep)Instance.Type;

	public static ISurvivorsRougeConditionStepEnd Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISurvivorsRougeConditionStepEnd? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepEnd
		{
			Instance = instance.Value
		};
	}
}
