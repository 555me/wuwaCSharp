using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Mowing;

[Controller(0)]
public class ActivityMowingController : ActivityControllerBase
{
	public int CurrentActivityId;

	private static ActivityMowingController? _Instance;

	public static ActivityMowingController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)23843, (Action<IMessage, CallbackStatus>)OnHarvestActivityPointNotify);
		Net.Instance.Register((ENotifyMessageId)22145, (Action<IMessage, CallbackStatus>)OnHarvestActivityLevelNotify);
		Net.Instance.Register((ENotifyMessageId)22031, (Action<IMessage, CallbackStatus>)OnHarvestActivityResultNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)23843);
		Net.Instance.UnRegister((ENotifyMessageId)22145);
		Net.Instance.UnRegister((ENotifyMessageId)22031);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
		EventSystem.Instance.Add(EEventName.LeaveInstanceDungeonConfirm, (Action)OnLeaveInstanceDungeonConfirm);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
		EventSystem.Instance.Remove(EEventName.LeaveInstanceDungeonConfirm, (Action)OnLeaveInstanceDungeonConfirm);
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityMowing";
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason _)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentActivityId == 0)
		{
			return;
		}
		ActivityMowingData mowingActivityData = GetMowingActivityData();
		if (mowingActivityData != null)
		{
			ref Nullable localConfig = ref mowingActivityData.LocalConfig;
			object obj;
			if (!localConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				Activity valueOrDefault = localConfig.GetValueOrDefault();
				obj = valueOrDefault.PreShowGuideQuest();
			}
			int[] array = (int[])obj;
			if (array != null && Array.IndexOf(array, questId) >= 0)
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, mowingActivityData.Id);
			}
		}
	}

	private void OnLeaveInstanceDungeonConfirm()
	{
		if (InstanceDungeonEntranceModel.Instance.IsMowingInstanceDungeon())
		{
			RequestExitDungeon();
		}
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityMowingSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		CurrentActivityId = data.Id;
		return new ActivityMowingData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public void RequestGetPointReward(int activityId, int rewardUid)
	{
		HarvestActivityPointRequest val = HarvestActivityPointRequest.Create();
		val.ActivityId = activityId;
		val.Id = rewardUid;
		Net.Instance.Call((ERequestMessageId)15260, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			HarvestActivityPointResponse val2 = (HarvestActivityPointResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26658);
			}
			else
			{
				ActivityMowingData activityMowingData = ActivityModel.Instance.GetActivityById(activityId) as ActivityMowingData;
				activityMowingData.SetPointRewardState(rewardUid);
				EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, activityId);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
				if (UiManager.Instance.IsViewOpen(EUiViewName.ActivityRewardPopUpView))
				{
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRewardPopUpView, activityMowingData.GetRewardViewData());
				}
			}
		}), 0);
	}

	public void RequestGetLevelReward(int activityId, int instanceId, int rewardUid)
	{
		HarvestActivityLevelRequest val = HarvestActivityLevelRequest.Create();
		val.ActivityId = activityId;
		val.InstId = instanceId;
		Net.Instance.Call((ERequestMessageId)27602, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			HarvestActivityLevelResponse val2 = (HarvestActivityLevelResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23959);
			}
			else
			{
				ActivityMowingData activityMowingData = ActivityModel.Instance.GetActivityById(activityId) as ActivityMowingData;
				activityMowingData.SetLevelRewardStateToGot(instanceId);
				EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, activityId);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
				if (UiManager.Instance.IsViewOpen(EUiViewName.ActivityRewardPopUpView))
				{
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRewardPopUpView, activityMowingData.GetRewardViewData());
				}
			}
		}), 0);
	}

	public void RequestSetDifficulty(int activityId, int diff)
	{
		HarvestActivityLevelDiffRequest val = HarvestActivityLevelDiffRequest.Create();
		val.ActivityId = activityId;
		val.Diff = diff;
		Net.Instance.Call((ERequestMessageId)16220, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			HarvestActivityLevelDiffResponse val2 = (HarvestActivityLevelDiffResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28299);
			}
			ActivityMowingData activityMowingData = ActivityModel.Instance.GetActivityById(activityId) as ActivityMowingData;
			if (activityMowingData?.MowingLevelInfoDict != null)
			{
				foreach (KeyValuePair<int, HarvestLevelReward> item in activityMowingData.MowingLevelInfoDict)
				{
					item.Value.Diff = diff;
				}
			}
			EventSystem.Instance.Emit(EEventName.OnRefreshInstancedRecommendLevel);
		}), 0);
	}

	public void RequestSetDifficultyAll(int activityId, int diff)
	{
		if (GetMowingActivityData() != null)
		{
			RequestSetDifficulty(activityId, diff);
		}
	}

	private void OnHarvestActivityPointNotify(IMessage? msg, CallbackStatus? status = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HarvestActivityPointNotify val = (HarvestActivityPointNotify)msg;
		(ActivityModel.Instance.GetActivityById(val.ActivityId) as ActivityMowingData).UpdatePointRewards(val);
		EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, val.ActivityId);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, val.ActivityId);
	}

	private void OnHarvestActivityLevelNotify(IMessage? msg, CallbackStatus? status = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HarvestActivityLevelNotify val = (HarvestActivityLevelNotify)msg;
		(ActivityModel.Instance.GetActivityById(val.ActivityId) as ActivityMowingData).UpdateLevelRewards(val);
		EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, val.ActivityId);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, val.ActivityId);
	}

	private void OnHarvestActivityResultNotify(IMessage? msg, CallbackStatus? status = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		HarvestActivityResultNotify val = (HarvestActivityResultNotify)msg;
		bool flag = (int)val.ErrorCode > 0;
		if (flag)
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 22031);
		}
		RewardExploreConfirmButtonData item = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "ConfirmBox_133_ButtonText_0",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = true,
			OnClickedCallback = (int _) =>
			{
				OnClickQuit();
			}
		};
		RewardExploreConfirmButtonData item2 = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "ConfirmBox_133_ButtonText_1",
			DescriptionTextId = "MowingHighestPoint",
			DescriptionArgs = new List<object> { val.HisPoint.ToString() },
			IsTimeDownCloseView = false,
			IsClickedCloseView = false,
			OnClickedCallback = (int _) =>
			{
				OnClickFight();
			}
		};
		RewardExploreRecordData rewardExploreRecordData = new RewardExploreRecordData
		{
			TitleTextId = "MowingCurrentPoint",
			Record = val.CurPoint.ToString(),
			IsNewRecord = (val.CurPoint > val.HisPoint)
		};
		ItemRewardController.Instance.OpenExploreRewardView(flag ? 3012 : 3013, !flag && val.Succ, null, flag ? null : rewardExploreRecordData, null, flag ? new List<IRewardExploreConfirmButton> { item } : new List<IRewardExploreConfirmButton> { item, item2 });
		static void OnClickFight()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			InstanceDungeonController.Instance.SingleInstReChallengeRequest();
		}
		static void OnClickQuit()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
		}
	}

	public void RequestExitDungeon()
	{
		HarvestActivityResultRequest val = HarvestActivityResultRequest.Create();
		Net.Instance.Call((ERequestMessageId)22854, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if ((int)(HarvestActivityResultResponse)msg == 0)
			{
				UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0));
			}
		}), 0);
	}

	public ActivityMowingData? GetMowingActivityData()
	{
		return ActivityModel.Instance.GetActivityById(CurrentActivityId) as ActivityMowingData;
	}

	public override bool GetActivityLevelUnlockState(int levelId)
	{
		return GetMowingActivityData()?.GetActivityLevelUnlockState(levelId) ?? true;
	}

	public bool IsMowingInstanceDungeon(int instanceId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (instanceId == 0)
		{
			return false;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (!config.HasValue)
		{
			return false;
		}
		InstanceDungeon valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.InstSubType == 19;
	}

	public int GetRecommendLevel(int instanceId, int worldLevel)
	{
		return GetMowingActivityData()?.GetLevelDiffRecommendLevel(instanceId) ?? 0;
	}

	public bool CheckIsActivityLevel(int instanceId)
	{
		return IsMowingInstanceDungeon(instanceId);
	}

	public static ActivityMowingController GetOrCreateInstance()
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
		_Instance = new ActivityMowingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMowingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
