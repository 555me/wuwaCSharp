using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;

public class ActivityMoonChasingData : ActivityBaseData
{
	public bool LimitTimeRewardOn;

	private readonly Dictionary<int, EActivityTaskState> LimitTimeRewardState = new Dictionary<int, EActivityTaskState>();

	public bool PermanentTargetOn;

	public EMoonChasingActivityFlow ActivityFlowState;

	protected override void PhraseEx(ActivityData data)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		LimitTimeRewardOn = false;
		PermanentTargetOn = false;
		ActivityFlowState = EMoonChasingActivityFlow.Activity;
		Nullable activityMoonChasingConfig = ActivityMoonChasingConfig.Instance.GetActivityMoonChasingConfig(Id);
		if (!activityMoonChasingConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "[ActivityMoonChasing] 活动配置不存在", new ReadOnlySpan<(string, object)>(("Id", (object)Id)));
			return;
		}
		TrackMoonActivity value = activityMoonChasingConfig.Value;
		LimitTimeRewardOn = value.ActivityReward;
		PermanentTargetOn = value.PermanentTarget;
		ActivityFlowState = ((value.ActivityButtonType != 0) ? EMoonChasingActivityFlow.Close : EMoonChasingActivityFlow.Activity);
		LimitTimeRewardState.Clear();
		ActivityTaskData trackMoonActivityTaskData = data.TrackMoonActivityTaskData;
		if (trackMoonActivityTaskData == null)
		{
			return;
		}
		foreach (ActivityTask activityTask in trackMoonActivityTaskData.ActivityTasks)
		{
			LimitTimeRewardState[activityTask.Id] = TaskStateResolver.TaskState[activityTask.Status];
		}
		if (LimitTimeRewardOn)
		{
			RefreshRewardPopView();
		}
	}

	public override bool NeedSelfControlFirstRedPoint()
	{
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (ActivityFlowState == EMoonChasingActivityFlow.Close)
		{
			return IsHasMoonChasingRedDot();
		}
		if (!IsHasLimitTimeReward() && !IsHasPermanentReward() && !IsHasHandbookReward())
		{
			return IsHasMoonChasingRedDot();
		}
		return true;
	}

	public bool IsPreStageQuestFinished()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityMoonChasingConfig = ActivityMoonChasingConfig.Instance.GetActivityMoonChasingConfig(Id);
		if (!activityMoonChasingConfig.HasValue)
		{
			return true;
		}
		TrackMoonActivity value = activityMoonChasingConfig.Value;
		int stageQuestId = value.StageQuestId;
		if (stageQuestId == 0)
		{
			return true;
		}
		return QuestNewModel.Instance.CheckQuestFinished(stageQuestId);
	}

	public int? GetPreStageQuestId()
	{
		return QuestNewModel.Instance.GetFirstShowQuestByType(1)?.Id;
	}

	public IActivityRewardViewData? GetAllRewardData()
	{
		List<IActivityRewardData> list = new List<IActivityRewardData>();
		foreach (KeyValuePair<int, EActivityTaskState> item in LimitTimeRewardState)
		{
			IActivityRewardData rewardStateInfo = GetRewardStateInfo(item.Key, item.Value);
			if (rewardStateInfo != null)
			{
				list.Add(rewardStateInfo);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		list.Sort(SortReward);
		ActivityRewardDataPage activityRewardDataPage = new ActivityRewardDataPage
		{
			DataList = list
		};
		ActivityRewardViewData activityRewardViewData = new ActivityRewardViewData();
		int num = 1;
		List<IActivityRewardDataPage> list2 = new List<IActivityRewardDataPage>(num);
		CollectionsMarshal.SetCount(list2, num);
		Span<IActivityRewardDataPage> span = CollectionsMarshal.AsSpan(list2);
		int index = 0;
		span[index] = activityRewardDataPage;
		activityRewardViewData.DataPageList = list2;
		activityRewardViewData.Source = EActivityRewardSource.MoonChasing;
		return activityRewardViewData;
	}

	private IActivityRewardData? GetRewardStateInfo(int id, EActivityTaskState state)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityMoonChasingRewardConfigById = ActivityMoonChasingConfig.Instance.GetActivityMoonChasingRewardConfigById(id);
		if (!activityMoonChasingRewardConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "[ActivityMoonChasing] 活动限时奖励配置无配置", new ReadOnlySpan<(string, object)>(("RewardId", (object)id)));
			return null;
		}
		TrackMoonActivityReward rewardInfoVal = activityMoonChasingRewardConfigById.Value;
		EActivityRewardState rewardState = EActivityRewardState.Disabled;
		string text = "";
		Action clickFunction = null;
		bool value = false;
		bool value2 = false;
		switch (state)
		{
		case EActivityTaskState.Active:
			if (rewardInfoVal.TargetFunc != 0)
			{
				int targetFunc = rewardInfoVal.TargetFunc;
				clickFunction = () =>
				{
					SkipTaskManager.RunByConfigId(targetFunc);
				};
				rewardState = EActivityRewardState.Enable;
				text = "Moonfiesta_Skip";
				value2 = true;
			}
			else
			{
				rewardState = EActivityRewardState.Disabled;
				text = "Moonfiesta_Underway";
			}
			break;
		case EActivityTaskState.FinishedAndUnclaimed:
			rewardState = EActivityRewardState.Enable;
			text = "Moonfiesta_AwardGet";
			value = true;
			clickFunction = () =>
			{
				ActivityMoonChasingController.Instance.TrackMoonActivityTargetRewardRequest(Id, rewardInfoVal.Id);
			};
			break;
		case EActivityTaskState.FinishedAndClaimed:
			rewardState = EActivityRewardState.Claimed;
			break;
		}
		if (!StringUtils.IsEmpty(text))
		{
			text = ConfigMultiTextLang.GetLocalTextNew(text, (string)null);
		}
		return new ActivityRewardData
		{
			Id = rewardInfoVal.Id,
			NameText = ConfigMultiTextLang.GetLocalTextNew(rewardInfoVal.TargetName, (string)null),
			RewardList = GetPreviewReward(rewardInfoVal.TargetReward).ToArray(),
			RewardState = rewardState,
			RewardButtonText = text,
			RewardButtonRedDot = value,
			ClickFunction = clickFunction,
			ClickFunctionAndCloseSelf = value2
		};
	}

	private int SortReward(IActivityRewardData a, IActivityRewardData b)
	{
		EActivityTaskState eActivityTaskState = LimitTimeRewardState[a.Id.Value];
		EActivityTaskState eActivityTaskState2 = LimitTimeRewardState[b.Id.Value];
		if (eActivityTaskState == eActivityTaskState2)
		{
			return a.Id.Value - b.Id.Value;
		}
		return eActivityTaskState - eActivityTaskState2;
	}

	public void SetRewardState(int id, EActivityTaskState state)
	{
		if (LimitTimeRewardState.ContainsKey(id))
		{
			LimitTimeRewardState[id] = state;
			RefreshRewardPopView();
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public bool IsHasLimitTimeReward()
	{
		if (!LimitTimeRewardOn)
		{
			return false;
		}
		foreach (EActivityTaskState value in LimitTimeRewardState.Values)
		{
			if (value == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshRewardPopView()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.ActivityRewardPopUpView))
		{
			IActivityRewardViewData allRewardData = GetAllRewardData();
			if (allRewardData != null)
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRewardPopUpView, allRewardData);
			}
		}
	}

	private bool IsHasPermanentReward()
	{
		if (!IsUnLock() || !GetPreGuideQuestFinishState())
		{
			return false;
		}
		if (!MoonChasingRewardModel.Instance.GetAllTaskDataRedDotState(withSpecialReward: true))
		{
			return MoonChasingRewardModel.Instance.GetShopRedDotState();
		}
		return true;
	}

	private bool IsHasHandbookReward()
	{
		return MoonChasingModel.Instance.HasHandbookRewardRedDot();
	}

	public bool IsHasMoonChasingRedDot()
	{
		if (!IsUnLock() || !GetPreGuideQuestFinishState())
		{
			return false;
		}
		if (ActivityFlowState == EMoonChasingActivityFlow.Close)
		{
			return MoonChasingModel.Instance.CheckMemoryRedDotState();
		}
		if (MoonChasingBuildingModel.Instance.CheckAllBuildingRedDotState())
		{
			return true;
		}
		MoonChasingModel instance = MoonChasingModel.Instance;
		if (instance != null && instance.CheckQuestRedDotState())
		{
			return true;
		}
		return false;
	}
}
