using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

[Controller(0)]
public class ActivityFishingController : ActivityControllerBase
{
	private static ActivityFishingController? _Instance;

	public static ActivityFishingController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("CantUseInMultiplayerMode");
			return;
		}
		if (!data.GetPreGuideQuestFinishState())
		{
			int unFinishPreGuideQuestId = data.GetUnFinishPreGuideQuestId();
			UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			return;
		}
		int num = FishingModel.Instance.GetShipData().GetLastPortId();
		if (num <= 0)
		{
			num = 1;
		}
		FishingPort fishingPortConfig = FishingConfig.Instance.GetFishingPortConfig(num);
		WorldMapController.Instance.FocalMarkItem(EMarkType.FishingDock, fishingPortConfig.MarkId);
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_FishingActivity";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityFishingSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivityFishingData();
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.FishingActivityUnlockView);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.FishingRefreshHandBookRewardView, (Action)OnRefreshRedDot);
		EventSystem.Instance.Add<IReadOnlyDictionary<int, HashSet<int>>>(EEventName.UnLockGoods, OnUnlockGoods);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.FishingRefreshHandBookRewardView, (Action)OnRefreshRedDot);
		EventSystem.Instance.Remove(EEventName.UnLockGoods, (Delegate)new Action<IReadOnlyDictionary<int, HashSet<int>>>(OnUnlockGoods));
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)28644, (Action<IMessage, CallbackStatus>)OnFishingActivityLimitTaskNotify);
		Net.Instance.Register((ENotifyMessageId)19138, (Action<IMessage, CallbackStatus>)OnFishingActivityMileStoneNotify);
		Net.Instance.Register((ENotifyMessageId)24887, (Action<IMessage, CallbackStatus>)OnFishingActivityMilestoneItemNumNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28644);
		Net.Instance.UnRegister((ENotifyMessageId)19138);
		Net.Instance.UnRegister((ENotifyMessageId)24887);
	}

	public static ActivityFishingData GetCurrentActivityData()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)37);
		ActivityFishingData result = null;
		if (currentActivitiesByType != null)
		{
			foreach (ActivityBaseData item in currentActivitiesByType)
			{
				result = item as ActivityFishingData;
			}
		}
		return result;
	}

	private static void OnFishingActivityLimitTaskNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FishingActivityLimitTaskNotify val = (FishingActivityLimitTaskNotify)msg;
		ActivityFishingData currentActivityData = GetCurrentActivityData();
		if (currentActivityData != null)
		{
			currentActivityData.RefreshLimitTimeTaskDataList((IEnumerable<ActivityTask>)val.ActivityTasks, emitEvent: true);
			currentActivityData.RefreshActivityRedDotState();
		}
	}

	private static void OnFishingActivityMileStoneNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FishingActivityMileStoneNotify val = (FishingActivityMileStoneNotify)msg;
		ActivityFishingData currentActivityData = GetCurrentActivityData();
		if (currentActivityData != null)
		{
			currentActivityData.RefreshMilestoneReward(val.MilestoneRewarded, emitEvent: true);
			currentActivityData.RefreshActivityRedDotState();
		}
	}

	private static void OnFishingActivityMilestoneItemNumNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FishingActivityMilestoneItemNumNotify val = (FishingActivityMilestoneItemNumNotify)msg;
		ActivityFishingData currentActivityData = GetCurrentActivityData();
		if (currentActivityData != null)
		{
			currentActivityData.MilestoneRewardItemAccumulate = val.MilestoneItemNum;
		}
	}

	private static void OnUnlockGoods(IReadOnlyDictionary<int, HashSet<int>> payShopMap)
	{
		if (payShopMap.ContainsKey(209))
		{
			OnRefreshRedDot();
		}
	}

	private static void OnRefreshRedDot()
	{
		GetCurrentActivityData()?.RefreshActivityRedDotState();
	}

	public static void FishingActivityLimitRewardRequest(int taskId)
	{
		FishingActivityLimitRewardRequest val = FishingActivityLimitRewardRequest.Create();
		val.TaskId = taskId;
		Net.Instance.Call((ERequestMessageId)26494, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FishingActivityLimitRewardResponse val2 = (FishingActivityLimitRewardResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23099);
			}
		}), 0);
	}

	public static void FishingActivityMilestoneRewardRequest(IEnumerable<int> ids)
	{
		FishingActivityMilestoneRewardRequest val = FishingActivityMilestoneRewardRequest.Create();
		ActivityFishingData currentActivityData = GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		val.ActivityId = currentActivityData.Id;
		val.MilestoneId.AddRange(ids);
		Net.Instance.Call((ERequestMessageId)25523, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FishingActivityMilestoneRewardResponse val2 = (FishingActivityMilestoneRewardResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21498);
			}
		}), 0);
	}

	public static ActivityFishingController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ActivityFishingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityFishingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
