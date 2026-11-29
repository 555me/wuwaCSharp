using Aki.Config;
using CSharpScript.Game.Module.Area;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class RoadBookTabItem : RoadBookTabItemBase
{
	public RoadBookTabItem(ActivityRoadBookData activityBaseData)
		: base(activityBaseData)
	{
	}

	public override void RefreshByData(RoadBookAreaData data, int index)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		base.RefreshByData(data, index);
		Area value = AreaConfig.Instance.GetAreaInfo(data.AreaId).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.Title);
		bool uIActive = ActivityBaseData.IsAreaTaskFinish(data.AreaId);
		bool areaRewardState = ActivityBaseData.GetAreaRewardState(data.AreaId);
		GetItem(2).SetUIActive(uIActive);
		GetItem(3).SetUIActive(!data.IsUnlock);
		GetItem(4).SetUIActive(areaRewardState);
	}
}
