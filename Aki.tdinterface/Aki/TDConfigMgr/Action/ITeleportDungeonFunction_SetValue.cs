using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ITeleportDungeonFunction_SetValue
{
	public EEnableFunctionType Type;

	public bool Enable;

	public List<int>? DungeonList;
}
