namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapQuickNavigate;

public class QuickNavigateDynamicData
{
	public EQuickNavigateItemType ItemType { get; set; }

	public int CountryId { get; set; }

	public int StateId { get; set; }

	public int AreaId { get; set; }

	public int Index { get; set; }

	public bool IsSelected { get; set; }

	public ERefreshNavigateType RefreshType { get; set; }

	public bool HasState { get; set; } = true;

	public bool IsExpand { get; set; }
}
