using System.Collections.Generic;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class WorldMapNavigateBundle
{
	public List<IWorldMapNavigateCountryData> CountryList { get; set; } = new List<IWorldMapNavigateCountryData>();

	public Dictionary<int, IWorldMapNavigateCountry> CountryMap { get; set; } = new Dictionary<int, IWorldMapNavigateCountry>();

	public Dictionary<int, IWorldMapNavigate> AreaMap { get; set; } = new Dictionary<int, IWorldMapNavigate>();
}
