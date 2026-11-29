using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestBuffActiveRangeT
{
	public IQuestBuffActiveCenterRangeT QuestBuffActiveCenterRange { get; set; }

	public List<int> QuestBuffActiveRangeEntities { get; set; }

	public List<int> QuestBuffActiveRangeAreaIds { get; set; }

	public byte NullMask { get; set; }

	public IQuestBuffActiveRangeT()
	{
		QuestBuffActiveCenterRange = null;
		QuestBuffActiveRangeEntities = null;
		QuestBuffActiveRangeAreaIds = null;
		NullMask = 0;
	}
}
