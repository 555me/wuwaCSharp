using CSharpScript.Game.Module.Map.MapDefine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapQuickNavigate;

public class QuickNavigateLoopScrollAreaGridItemData
{
	public int Index;

	public IWorldMapNavigate? AreaNavigateInfo;

	public bool IsSelected;

	public ERefreshNavigateType RefreshType;
}
