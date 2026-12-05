using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeScheduleConfigT
{
	public string TimeScheduleTag { get; set; }

	public List<int> TargetEntityIds { get; set; }

	public ITimeScheduleGenerateDynamicEntityT GenerateDynamicEntity { get; set; }

	public IConditionGroupT Conditions { get; set; }

	public ITimeScheduleConfigT()
	{
		TimeScheduleTag = null;
		TargetEntityIds = null;
		GenerateDynamicEntity = null;
		Conditions = null;
	}
}
