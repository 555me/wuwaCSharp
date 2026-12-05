using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IWaitTimeConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int Days { get; set; }

	public int Hours { get; set; }

	public int Minutes { get; set; }

	public int Seconds { get; set; }

	public IWaitTimeConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Days = 0;
		Hours = 0;
		Minutes = 0;
		Seconds = 0;
	}
}
