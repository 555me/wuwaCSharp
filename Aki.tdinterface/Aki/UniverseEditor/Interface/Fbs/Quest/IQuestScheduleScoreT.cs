namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleScoreT
{
	public EQuestScheduleType Type { get; set; }

	public IQuestScheduleScoreT()
	{
		Type = EQuestScheduleType.None;
	}
}
