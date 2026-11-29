using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ITeleportToPosInWorldT
{
	public EGmCommand Type { get; set; }

	public IPosAT Pos { get; set; }

	public int DungeonId { get; set; }

	public byte NullMask { get; set; }

	public ITeleportToPosInWorldT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		Pos = null;
		DungeonId = 0;
		NullMask = 0;
	}
}
