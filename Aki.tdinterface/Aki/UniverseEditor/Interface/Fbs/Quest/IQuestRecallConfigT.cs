using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestRecallConfigT
{
	public int RecallId { get; set; }

	public List<IRecallEntityListT> RecallEntityList { get; set; }

	public IQuestRecallConfigT()
	{
		RecallId = 0;
		RecallEntityList = null;
	}
}
