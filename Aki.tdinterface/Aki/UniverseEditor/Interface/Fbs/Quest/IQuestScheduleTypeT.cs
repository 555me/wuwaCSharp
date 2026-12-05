namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleTypeT
{
	public EQuestScheduleType Type { get; set; }

	public IQuestScheduleTypeT()
	{
		Type = EQuestScheduleType.None;
	}
}
