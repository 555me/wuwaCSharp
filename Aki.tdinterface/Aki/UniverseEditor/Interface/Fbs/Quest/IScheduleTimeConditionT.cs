using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IScheduleTimeConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public IBaseTimeT StartTime { get; set; }

	public IBaseTimeT EndTime { get; set; }

	public int Day { get; set; }

	public byte NullMask { get; set; }

	public IScheduleTimeConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		StartTime = null;
		EndTime = null;
		Day = 0;
		NullMask = 0;
	}
}
