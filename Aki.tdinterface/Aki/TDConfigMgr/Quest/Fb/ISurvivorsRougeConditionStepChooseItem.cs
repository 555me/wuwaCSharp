using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISurvivorsRougeConditionStepChooseItem : ISurvivorsRougeConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISurvivorsRougeConditionStepChooseItem Instance;

	public override ESurvivorsRougeConditionStep Type => (ESurvivorsRougeConditionStep)Instance.Type;

	public static ISurvivorsRougeConditionStepChooseItem Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISurvivorsRougeConditionStepChooseItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepChooseItem
		{
			Instance = instance.Value
		};
	}
}
