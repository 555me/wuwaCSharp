using System;

namespace CSharpScript.Game.Module.Roulette.View;

public class GridRedDotInfo
{
	public ERouletteExploreId Id { get; set; }

	public Func<AssemblyGridData, bool> CheckFunction { get; set; }
}
