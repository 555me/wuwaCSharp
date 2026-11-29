using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ILoopTeleportVolumeFunctionT
{
	public int Id { get; set; }

	public string Desc { get; set; }

	public int DungeonId { get; set; }

	public int VolumeId { get; set; }

	public IConditionGroupT Conditions { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public List<ILoopTeleportClientPlayEffectLogicT> ClientLogic { get; set; }

	public byte NullMask { get; set; }

	public ILoopTeleportVolumeFunctionT()
	{
		Id = 0;
		Desc = null;
		DungeonId = 0;
		VolumeId = 0;
		Conditions = null;
		Actions = null;
		ClientLogic = null;
		NullMask = 0;
	}
}
