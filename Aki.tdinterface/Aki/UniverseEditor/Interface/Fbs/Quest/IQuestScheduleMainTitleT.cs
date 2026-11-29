namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleMainTitleT
{
	public string TidTitle { get; set; }

	public TQuestScheduleUnion QuestScheduleType { get; set; }

	public int CustomIcon { get; set; }

	public byte NullMask { get; set; }

	public IQuestScheduleMainTitleT()
	{
		TidTitle = null;
		QuestScheduleType = null;
		CustomIcon = 0;
		NullMask = 0;
	}
}
