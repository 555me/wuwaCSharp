using System.Collections.Generic;

namespace CSharpScript.Game.Module.TrapDefense;

public class ITrapDefenseResultUnlockTab
{
	public ETrapDefenseResultUnlockType Type { get; set; }

	public List<ITrapDefenseResultUnlockInfo> DataList { get; set; }
}
