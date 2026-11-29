namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapQuickNavigate;

public interface ISelectionInfo
{
	int FirstIndex { get; set; }

	int SecondIndex { get; set; }

	int CountryId { get; set; }

	bool ExpandCountry { get; set; }

	int StateId { get; set; }

	int AreaId { get; set; }
}
