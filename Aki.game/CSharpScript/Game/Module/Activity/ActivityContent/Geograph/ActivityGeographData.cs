using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class ActivityGeographData : ActivityBaseData
{
	protected override void OnInit(ActivityData data)
	{
		ActivityGeographModel.Instance.SetActivityData(this);
	}

	protected override void PhraseEx(ActivityData data)
	{
		GeographActivityInfo geographActivityInfo = data.GeographActivityInfo;
		if (geographActivityInfo != null)
		{
			ActivityGeographModel.Instance.ResetLevels((IEnumerable<GeographLevelInfo>?)geographActivityInfo.LevelInfos);
			EventSystem.Instance.Emit(EEventName.GeographActivityDataRefresh);
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		return ActivityGeographModel.Instance.HasAnyRedDot();
	}

	protected override bool GetExDataFinishShowState()
	{
		return ActivityGeographModel.Instance.IsAllLevelRewarded();
	}

	public bool CheckRedDot()
	{
		if (!IsUnLock())
		{
			return false;
		}
		return GetExDataRedPointShowState();
	}
}
