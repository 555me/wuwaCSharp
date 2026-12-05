using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ILevelPlayRecallConfigT
{
	public int RecallId { get; set; }

	public List<int> RecallEntityList { get; set; }

	public ILevelPlayRecallConfigT()
	{
		RecallId = 0;
		RecallEntityList = null;
	}
}
