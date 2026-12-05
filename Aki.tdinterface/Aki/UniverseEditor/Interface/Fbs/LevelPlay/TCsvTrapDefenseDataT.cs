using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TCsvTrapDefenseDataT
{
	public int Id { get; set; }

	public List<ITrapDefenseBatchT> Batches { get; set; }

	public TCsvTrapDefenseDataT()
	{
		Id = 0;
		Batches = null;
	}
}
