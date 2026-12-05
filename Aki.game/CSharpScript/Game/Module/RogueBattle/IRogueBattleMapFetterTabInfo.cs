using System.Collections.Generic;

namespace CSharpScript.Game.Module.RogueBattle;

public interface IRogueBattleMapFetterTabInfo
{
	bool IsSelected { get; set; }

	List<int> Config { get; set; }
}
