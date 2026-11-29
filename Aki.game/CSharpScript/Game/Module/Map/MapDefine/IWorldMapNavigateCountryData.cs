namespace CSharpScript.Game.Module.Map.MapDefine;

public interface IWorldMapNavigateCountryData
{
	int CountryId { get; }

	IWorldMapNavigateCountry NavigateCountry { get; set; }
}
