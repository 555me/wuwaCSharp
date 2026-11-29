using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportDungeonPosT
{
	public int DungeonId { get; set; }

	public IVectorInfoT TeleportPos { get; set; }

	public ITeleportDungeonPosT()
	{
		DungeonId = 0;
		TeleportPos = null;
	}
}
