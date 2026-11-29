namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapQuickNavigate;

public class SelectionInfo : ISelectionInfo
{
	public int FirstIndex { get; set; }

	public int SecondIndex { get; set; }

	public int CountryId { get; set; }

	public bool ExpandCountry { get; set; }

	public int StateId { get; set; }

	public int AreaId { get; set; }
}
