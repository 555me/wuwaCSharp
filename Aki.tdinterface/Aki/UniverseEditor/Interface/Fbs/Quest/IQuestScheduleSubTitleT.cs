using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleSubTitleT
{
	public string TidTitle { get; set; }

	public TQuestScheduleUnion QuestScheduleType { get; set; }

	public IConditionGroupT ShowConditions { get; set; }

	public int CustomIcon { get; set; }

	public IProgressBarT ProgressBar { get; set; }

	public List<IConditionTextT> ConditionText { get; set; }

	public bool BlankTitleStillShow { get; set; }

	public List<ICustomPlaceholderBindingProgressT> CustomPlaceholderBindingProgressList { get; set; }

	public byte NullMask { get; set; }

	public IQuestScheduleSubTitleT()
	{
		TidTitle = null;
		QuestScheduleType = null;
		ShowConditions = null;
		CustomIcon = 0;
		ProgressBar = null;
		ConditionText = null;
		BlankTitleStillShow = false;
		CustomPlaceholderBindingProgressList = null;
		NullMask = 0;
	}
}
