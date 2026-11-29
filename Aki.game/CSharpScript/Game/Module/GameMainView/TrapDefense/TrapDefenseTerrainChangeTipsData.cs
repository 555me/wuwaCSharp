using System;

namespace CSharpScript.Game.Module.GameMainView.TrapDefense;

public class TrapDefenseTerrainChangeTipsData : ITrapDefenseTerrainChangeTipsData
{
	public Action? Callback { get; set; }
}
