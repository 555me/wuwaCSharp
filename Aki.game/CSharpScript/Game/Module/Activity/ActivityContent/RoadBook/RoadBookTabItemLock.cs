using Aki.Config;
using CSharpScript.Game.Module.Area;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class RoadBookTabItemLock : RoadBookTabItemBase
{
	public RoadBookTabItemLock(ActivityRoadBookData activityBaseData)
		: base(activityBaseData)
	{
	}

	protected override void OnStart()
	{
		GetItem(2).SetUIActive(false);
		GetItem(3).SetUIActive(true);
		GetItem(4).SetUIActive(false);
	}

	public override void RefreshByData(RoadBookAreaData data, int index)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		base.RefreshByData(data, index);
		Area value = AreaConfig.Instance.GetAreaInfo(data.AreaId).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.Title);
	}
}
