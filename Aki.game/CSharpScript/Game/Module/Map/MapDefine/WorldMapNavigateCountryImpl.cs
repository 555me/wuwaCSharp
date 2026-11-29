using System.Collections.Generic;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class WorldMapNavigateCountryImpl : IWorldMapNavigateCountry
{
	public Dictionary<int, IWorldMapNavigateState>? StateMap { get; set; }

	public List<IWorldMapNavigate> AreaNavigateList { get; set; } = new List<IWorldMapNavigate>();
}
