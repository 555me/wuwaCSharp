namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleEntityHPT
{
	public EQuestScheduleType Type { get; set; }

	public int EntityId { get; set; }

	public IQuestScheduleEntityHPT()
	{
		Type = EQuestScheduleType.None;
		EntityId = 0;
	}
}
