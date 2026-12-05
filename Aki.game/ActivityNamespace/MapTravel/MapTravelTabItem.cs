using System;
using Aki.Config;
using CSharpScript.Game.Module.Area;
using UnrealEngine;

namespace ActivityNamespace.MapTravel;

public class MapTravelTabItem : MapTravelTabItemBase
{
	private new class ETabComponents
	{
		public const int Toggle = 0;

		public const int Name = 1;

		public const int SpriteDone = 2;

		public const int SpriteLock = 3;

		public const int RedDot = 4;
	}

	public MapTravelTabItem(ActivityMapTravelData activityBaseData)
		: base(activityBaseData)
	{
	}

	public override void RefreshByData(MapTravelAreaData data, int index)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		base.RefreshByData(data, index);
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(data.AreaId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		Area value = areaInfo.Value;
		instance.SetLocalTextNew(text, value.Title);
		bool uIActive = ActivityBaseData.IsAreaTaskFinish(data.AreaId);
		bool areaRewardState = ActivityBaseData.GetAreaRewardState(data.AreaId);
		GetItem(2).SetUIActive(uIActive);
		GetItem(3).SetUIActive(!data.IsUnlock);
		GetItem(4).SetUIActive(areaRewardState);
	}
}
