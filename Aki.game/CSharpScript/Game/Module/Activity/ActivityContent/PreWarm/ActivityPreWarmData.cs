using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;

public class ActivityPreWarmData : ActivityBaseData
{
	protected override void PhraseEx(ActivityData data)
	{
		ActivityPreWarmModel.Instance?.CreateCollectItemData(Id);
	}

	public override bool GetExDataRedPointShowState()
	{
		return IsHasNewQuestRedDot();
	}

	public bool IsHasNewQuestRedDot()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		Dictionary<int, ActivityPreWarmCollectItemData> dictionary = ActivityPreWarmModel.Instance?.GetAllCollectItemData();
		if (dictionary == null)
		{
			return false;
		}
		foreach (ActivityPreWarmCollectItemData value in dictionary.Values)
		{
			int? questId = value.GetQuestId();
			if (questId.HasValue && (int)(QuestNewModel.Instance?.GetQuestState(questId.Value)).GetValueOrDefault() == 2 && ActivityModel.Instance.GetActivityCacheData(Id, 1, questId.Value, 0, 0) == 1)
			{
				return true;
			}
		}
		return false;
	}

	public void RemoveQuestRedDot(int questId)
	{
		if (ActivityModel.Instance?.GetActivityCacheData(Id, 1, questId, 0, 0) == 1)
		{
			ActivityModel.Instance?.SaveActivityData(Id, questId, 0, 0, 0);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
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
		return ActivityPreWarmModel.Instance.IsAllFinish();
	}
}
