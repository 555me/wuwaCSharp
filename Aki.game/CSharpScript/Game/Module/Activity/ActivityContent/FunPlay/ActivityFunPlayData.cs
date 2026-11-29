using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;

public class ActivityFunPlayData : ActivityBaseData
{
	public const int CLICKKEY = 100;

	public const int CLICKQUESTKEY = 200;

	protected override void PhraseEx(ActivityData data)
	{
		FunPlayActivityInfo funPlayActivityInfo = data.FunPlayActivityInfo;
		RepeatedField<FunPlayChallengeInfo> val = ((funPlayActivityInfo != null) ? funPlayActivityInfo.FunPlayChallengeInfos : null);
		if (val != null)
		{
			ActivityFunPlayModel.Instance.CreateChallengeData(NoLinq.ToArray<FunPlayChallengeInfo>((IEnumerable<FunPlayChallengeInfo>)val), Id);
		}
	}

	public bool CheckRedDot()
	{
		if (!GetPreGuideQuestFinishState())
		{
			return CheckPreQuestUnFinishRedDot();
		}
		return CheckPreQuestFinishedRedDot();
	}

	public bool CheckPreQuestFinishedRedDot()
	{
		if (GetClickRedDotState(100))
		{
			return true;
		}
		return ActivityFunPlayModel.Instance.GetHasInternalRedDot();
	}

	public bool CheckPreQuestUnFinishRedDot()
	{
		if (GetClickRedDotState(200))
		{
			return true;
		}
		return false;
	}

	public bool GetClickRedDotState(int key)
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, key, 0, 0) == 0;
	}

	public void SetClickRedDotState()
	{
		ActivityModel.Instance.SaveActivityData(Id, 100, 0, 0, 1);
		ActivityModel.Instance.SaveActivityData(Id, 200, 0, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public override bool GetExDataRedPointShowState()
	{
		return CheckRedDot();
	}

	protected override bool GetExDataFinishShowState()
	{
		if (!IsUnLock())
		{
			return false;
		}
		if (!GetPreGuideQuestFinishState())
		{
			return false;
		}
		return ActivityFunPlayModel.Instance.IsAllRewardClaimed();
	}
}
