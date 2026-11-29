using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IAreaQuestTrackingT
{
	public int QuestId { get; set; }

	public int NodeId { get; set; }

	public List<int> AreaIds { get; set; }

	public IAreaQuestTrackingT()
	{
		QuestId = 0;
		NodeId = 0;
		AreaIds = null;
	}
}
