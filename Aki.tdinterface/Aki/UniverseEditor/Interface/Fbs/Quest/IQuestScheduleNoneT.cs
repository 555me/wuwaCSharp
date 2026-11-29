namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleNoneT
{
	public EQuestScheduleType Type { get; set; }

	public IQuestScheduleNoneT()
	{
		Type = EQuestScheduleType.None;
	}
}
