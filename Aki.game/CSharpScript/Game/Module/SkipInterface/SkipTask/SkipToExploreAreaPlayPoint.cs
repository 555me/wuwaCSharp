using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToExploreAreaPlayPoint : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		string s = (string)data[0];
		string s2 = (string)data[1];
		int areaId = int.Parse(s);
		int levelOneAreaId = AreaConfig.Instance.GetLevelOneAreaId(areaId);
		if (levelOneAreaId <= 0)
		{
			Finish();
			return;
		}
		int num = int.Parse(s2);
		if (num == 0)
		{
			Finish();
			return;
		}
		WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams();
		worldMapViewOpenParams.MarkId = null;
		worldMapViewOpenParams.MarkType = EMarkType.None;
		worldMapViewOpenParams.FocusExplorePlayPoint = new int[2] { levelOneAreaId, num };
		WorldMapViewOpenParams data2 = worldMapViewOpenParams;
		WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data2);
		Finish();
	}
}
