using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToMoonChasingBase : global::SkipTask
{
	public bool CheckMainViewOpen()
	{
		return UiManager.Instance.GetViewByName(EUiViewName.MoonChasingMainView) != null;
	}

	public void SkipToMap(int activityId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityMoonChasingConfig = ActivityMoonChasingConfig.Instance.GetActivityMoonChasingConfig(activityId);
		if (activityMoonChasingConfig.HasValue)
		{
			WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams();
			TrackMoonActivity value = activityMoonChasingConfig.Value;
			worldMapViewOpenParams.MarkId = value.FocusMarkId;
			worldMapViewOpenParams.MarkType = EMarkType.SmallTeleport;
			WorldMapViewOpenParams data = worldMapViewOpenParams;
			WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
		}
	}
}
