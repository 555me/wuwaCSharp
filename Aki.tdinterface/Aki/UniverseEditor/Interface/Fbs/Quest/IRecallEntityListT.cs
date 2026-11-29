using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRecallEntityListT
{
	public int LevelId { get; set; }

	public List<int> EntityList { get; set; }

	public IRecallEntityListT()
	{
		LevelId = 0;
		EntityList = null;
	}
}
