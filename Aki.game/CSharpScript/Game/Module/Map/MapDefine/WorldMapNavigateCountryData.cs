namespace CSharpScript.Game.Module.Map.MapDefine;

public class WorldMapNavigateCountryData : IWorldMapNavigateCountryData
{
	public int CountryId { get; set; }

	public IWorldMapNavigateCountry NavigateCountry { get; set; }
}
