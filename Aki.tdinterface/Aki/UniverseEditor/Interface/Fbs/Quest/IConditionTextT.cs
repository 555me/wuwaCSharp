using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IConditionTextT
{
	public IConditionGroupT Condition { get; set; }

	public string TidTitle { get; set; }

	public TQuestScheduleUnion QuestScheduleType { get; set; }

	public IProgressBarT ProgressBar { get; set; }

	public IConditionTextT()
	{
		Condition = null;
		TidTitle = null;
		QuestScheduleType = null;
		ProgressBar = null;
	}
}
