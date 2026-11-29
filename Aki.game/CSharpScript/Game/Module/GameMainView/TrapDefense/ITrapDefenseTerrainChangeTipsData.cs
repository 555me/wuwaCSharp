using System;

namespace CSharpScript.Game.Module.GameMainView.TrapDefense;

public interface ITrapDefenseTerrainChangeTipsData
{
	Action? Callback { get; set; }
}
