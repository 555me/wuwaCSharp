using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

[Controller(0)]
public class ActivityRoadBookController : ActivityControllerBase
{
	private static ActivityRoadBookController? _Instance;

	public static ActivityRoadBookController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)17851, (Action<IMessage, CallbackStatus>)OnRoadBookInfoUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17851);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_MapThemeHall30";
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ActivityRoadBookData roadBookData = GetRoadBookData();
		if (roadBookData == null)
		{
			return;
		}
		RoadBookConfig activityConfig = roadBookData.GetActivityConfig();
		if (activityConfig.ExpItemId == configId)
		{
			if (roadBookData.CanTravelLevelUp())
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, roadBookData.Id);
			}
			TryOpenLevelTipsView(roadBookData);
		}
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewRoadBook();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivityRoadBookData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public ActivityRoadBookData? GetRoadBookData()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)76);
		ActivityRoadBookData result = null;
		if (currentActivitiesByType != null && currentActivitiesByType.Count > 0)
		{
			result = currentActivitiesByType[0] as ActivityRoadBookData;
		}
		return result;
	}

	private void OnRoadBookInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoadBookInfoUpdateNotify val = (RoadBookInfoUpdateNotify)msg;
		ActivityRoadBookData roadBookData = GetRoadBookData();
		if (roadBookData != null)
		{
			if (val.ActivityTask != null)
			{
				roadBookData.RefreshTravelTaskData(val.ActivityTask);
			}
			if (val.MotorcycleLevel != null)
			{
				roadBookData.RefreshMotorChallengePlayData(val.MotorcycleLevel);
			}
			if (val.HasUnLockArea)
			{
				roadBookData.UnlockAreaData(val.UnLockArea);
			}
			if (val.HasUnLockMonsterId)
			{
				roadBookData.UnlockPhantom(val.UnLockMonsterId);
			}
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, roadBookData.Id);
		}
	}

	public void RequestRoadBookLevelUp(Action<bool>? callback = null)
	{
		RoadBookLevelUpRequest val = RoadBookLevelUpRequest.Create();
		Net.Instance.Call((ERequestMessageId)21243, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			RoadBookLevelUpResponse val2 = (RoadBookLevelUpResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20325);
				callback?.Invoke(obj: false);
			}
			else
			{
				ActivityRoadBookData roadBookData = GetRoadBookData();
				if (roadBookData == null)
				{
					callback?.Invoke(obj: false);
				}
				else
				{
					roadBookData.TravelLevel++;
					callback?.Invoke(obj: true);
					roadBookData.RefreshActivityRedDotState();
					TryOpenLevelTipsView(roadBookData);
				}
			}
		}), 0);
	}

	public void RequestMultiRoadBookTaskReward(int[] ids)
	{
		if (ids == null || ids.Length == 0)
		{
			return;
		}
		RoadBookTaskRewardRequest val = RoadBookTaskRewardRequest.Create();
		val.TaskIds.AddRange((IEnumerable<int>)ids);
		Net.Instance.Call((ERequestMessageId)24844, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoadBookTaskRewardResponse val2 = (RoadBookTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21430);
				}
				else
				{
					ActivityRoadBookData roadBookData = GetRoadBookData();
					if (roadBookData != null)
					{
						int[] array = ids;
						foreach (int travelTaskDataDone in array)
						{
							roadBookData.SetTravelTaskDataDone(travelTaskDataDone);
						}
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, roadBookData.Id);
						EventSystem.Instance.Emit(EEventName.RoadBookTaskRefresh);
					}
				}
			}
		}), 0);
	}

	public void RequestTakeTaskFinalReward()
	{
		RoadBookFullRewardRequest val = RoadBookFullRewardRequest.Create();
		Net.Instance.Call((ERequestMessageId)22600, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoadBookFullRewardResponse val2 = (RoadBookFullRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23701);
				}
				else
				{
					ActivityRoadBookData roadBookData = GetRoadBookData();
					if (roadBookData != null)
					{
						roadBookData.TaskFinalRewardData.IsReceived = true;
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, roadBookData.Id);
						EventSystem.Instance.Emit(EEventName.RoadBookTaskRefresh);
					}
				}
			}
		}), 0);
	}

	public void RequestMultiTakeMotorChallengeReward(int[] rewardIds)
	{
		if (rewardIds == null || rewardIds.Length == 0)
		{
			return;
		}
		RoadBookMotorRewardRequest val = RoadBookMotorRewardRequest.Create();
		val.TaskIds.AddRange((IEnumerable<int>)rewardIds);
		Net.Instance.Call((ERequestMessageId)29595, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoadBookMotorRewardResponse val2 = (RoadBookMotorRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19669);
				}
				else
				{
					ActivityRoadBookData roadBookData = GetRoadBookData();
					if (roadBookData != null)
					{
						int[] array = rewardIds;
						foreach (int motorChallengeRewardDone in array)
						{
							roadBookData.SetMotorChallengeRewardDone(motorChallengeRewardDone);
						}
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, roadBookData.Id);
						EventSystem.Instance.Emit(EEventName.RoadBookMotorRefresh);
					}
				}
			}
		}), 0);
	}

	private void TryOpenLevelTipsView(ActivityRoadBookData data)
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.RoadBookLevelTipsView))
		{
			UiManager.Instance.OpenView(EUiViewName.RoadBookLevelTipsView, data);
		}
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityUnlockTipRoadBookView);
	}

	public static ActivityRoadBookController GetOrCreateInstance()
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
		_Instance = new ActivityRoadBookController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRoadBookController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
