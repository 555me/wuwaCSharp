using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeScheduleGenerateDynamicEntityT
{
	public ITimeScheduleFixedIntervalRefreshT GenerateParams { get; set; }

	public ITimeScheduleEntityTemplateNpcSourceT NpcSource { get; set; }

	public IConditionGroupT Conditions { get; set; }

	public ITimeScheduleGenerateDynamicEntityT()
	{
		GenerateParams = null;
		NpcSource = null;
		Conditions = null;
	}
}
