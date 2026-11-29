namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleProgressValueT
{
	public EQuestScheduleType Type { get; set; }

	public int TargetProgressEntity { get; set; }

	public IQuestScheduleProgressValueT()
	{
		Type = EQuestScheduleType.None;
		TargetProgressEntity = 0;
	}
}
