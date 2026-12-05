using System.Collections.Generic;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapFetterTabInfo : IRogueBattleMapFetterTabInfo
{
	public bool IsSelected { get; set; }

	public List<int> Config { get; set; } = new List<int>();
}
