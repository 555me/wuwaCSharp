using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleChildQuestCompletedCountT
{
	public EQuestScheduleType Type { get; set; }

	public List<int> AssociatedChildQuestIds { get; set; }

	public IQuestScheduleChildQuestCompletedCountT()
	{
		Type = EQuestScheduleType.None;
		AssociatedChildQuestIds = null;
	}
}
