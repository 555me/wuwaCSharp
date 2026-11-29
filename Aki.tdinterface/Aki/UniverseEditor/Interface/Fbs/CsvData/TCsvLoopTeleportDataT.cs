using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class TCsvLoopTeleportDataT
{
	public int Id { get; set; }

	public IConditionGroupT Conditions { get; set; }

	public List<ILoopTeleportClientLogicItemBase_UnionUnion> ClientLogic { get; set; }

	public TCsvLoopTeleportDataT()
	{
		Id = 0;
		Conditions = null;
		ClientLogic = null;
	}
}
