using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ITrapDefenseBatchT
{
	public List<int> Ids { get; set; }

	public int RepeatTimes { get; set; }

	public ITrapDefenseBatchT()
	{
		Ids = null;
		RepeatTimes = 0;
	}
}
