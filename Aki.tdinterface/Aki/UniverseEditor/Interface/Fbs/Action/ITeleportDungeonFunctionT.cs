using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportDungeonFunctionT
{
	public EEnableFunctionType Type { get; set; }

	public bool Enable { get; set; }

	public List<int> DungeonList { get; set; }

	public byte NullMask { get; set; }

	public ITeleportDungeonFunctionT()
	{
		Type = EEnableFunctionType.TeleportDungeon;
		Enable = false;
		DungeonList = null;
		NullMask = 0;
	}
}
