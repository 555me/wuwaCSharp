using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToExploreAreaDetailView : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		string s = (string)data[0];
		string text = ((data.Length > 1) ? ((string)data[1]) : null);
		int areaId = int.Parse(s);
		int levelOneAreaId = AreaConfig.Instance.GetLevelOneAreaId(areaId);
		if (levelOneAreaId <= 0)
		{
			Finish();
			return;
		}
		EExploreType? exploreType = ((!string.IsNullOrEmpty(text)) ? new EExploreType?((EExploreType)int.Parse(text)) : ((EExploreType?)null));
		WorldMapController.Instance.SkipToExploreAreaDetailView(levelOneAreaId, exploreType);
		Finish();
	}
}
