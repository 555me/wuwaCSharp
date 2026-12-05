using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

[Controller(0)]
public class ActivityRealmBetweenController : ActivityControllerBase
{
	private static ActivityRealmBetweenController? _Instance;

	public static ActivityRealmBetweenController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)25055, (Action<IMessage, CallbackStatus>)OnRealmBetweenInfoUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25055);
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
		return "UiItem_MapThemeHall35";
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ActivityRealmBetweenData realmBetweenData = GetRealmBetweenData();
		if (realmBetweenData == null)
		{
			return;
		}
		RealmBetweenConfig activityConfig = realmBetweenData.GetActivityConfig();
		if (activityConfig.ExpItemId == configId)
		{
			if (realmBetweenData.CanTravelLevelUp())
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, realmBetweenData.Id);
			}
			TryOpenLevelTipsView(realmBetweenData);
		}
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewRealmBetween();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivityRealmBetweenData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public ActivityRealmBetweenData? GetRealmBetweenData()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)105);
		ActivityRealmBetweenData result = null;
		if (currentActivitiesByType != null && currentActivitiesByType.Count > 0)
		{
			result = currentActivitiesByType[0] as ActivityRealmBetweenData;
		}
		return result;
	}

	private void OnRealmBetweenInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RealmBetweenInfoUpdateNotify val = (RealmBetweenInfoUpdateNotify)msg;
		ActivityRealmBetweenData realmBetweenData = GetRealmBetweenData();
		if (realmBetweenData != null)
		{
			if (val.ActivityTask != null)
			{
				realmBetweenData.RefreshTravelTaskData(val.ActivityTask);
			}
			if (val.MotorcycleLevel != null)
			{
				realmBetweenData.RefreshMotorChallengePlayData(val.MotorcycleLevel);
			}
			if (val.HasUnLockArea)
			{
				realmBetweenData.OnNewAreaUnlocked(val.UnLockArea);
				EventSystem.Instance.Emit(EEventName.RealmBetweenTaskRefresh);
			}
			if (val.HasUnLockMonsterId)
			{
				realmBetweenData.UnlockPhantom(val.UnLockMonsterId);
			}
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, realmBetweenData.Id);
		}
	}

	public void RequestRealmBetweenLevelUp(Action<bool>? callback = null)
	{
		RealmBetweenLevelUpRequest val = RealmBetweenLevelUpRequest.Create();
		Net.Instance.Call((ERequestMessageId)27479, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			RealmBetweenLevelUpResponse val2 = (RealmBetweenLevelUpResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27232);
				callback?.Invoke(obj: false);
			}
			else
			{
				ActivityRealmBetweenData realmBetweenData = GetRealmBetweenData();
				if (realmBetweenData == null)
				{
					callback?.Invoke(obj: false);
				}
				else
				{
					realmBetweenData.TravelLevel++;
					callback?.Invoke(obj: true);
					realmBetweenData.RefreshActivityRedDotState();
					TryOpenLevelTipsView(realmBetweenData);
				}
			}
		}), 0);
	}

	public void RequestMultiRealmBetweenTaskReward(int[] ids)
	{
		if (ids == null || ids.Length == 0)
		{
			return;
		}
		RealmBetweenTaskRewardRequest val = RealmBetweenTaskRewardRequest.Create();
		val.TaskIds.AddRange((IEnumerable<int>)ids);
		Net.Instance.Call((ERequestMessageId)19830, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RealmBetweenTaskRewardResponse val2 = (RealmBetweenTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26868);
				}
				else
				{
					ActivityRealmBetweenData realmBetweenData = GetRealmBetweenData();
					if (realmBetweenData != null)
					{
						int[] array = ids;
						foreach (int travelTaskDataDone in array)
						{
							realmBetweenData.SetTravelTaskDataDone(travelTaskDataDone);
						}
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, realmBetweenData.Id);
						EventSystem.Instance.Emit(EEventName.RealmBetweenTaskRefresh);
					}
				}
			}
		}), 0);
	}

	public void RequestTakeTaskFinalReward()
	{
		RealmBetweenFullRewardRequest val = RealmBetweenFullRewardRequest.Create();
		Net.Instance.Call((ERequestMessageId)15385, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RealmBetweenFullRewardResponse val2 = (RealmBetweenFullRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18737);
				}
				else
				{
					ActivityRealmBetweenData realmBetweenData = GetRealmBetweenData();
					if (realmBetweenData != null)
					{
						realmBetweenData.TaskFinalRewardData.IsReceived = true;
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, realmBetweenData.Id);
						EventSystem.Instance.Emit(EEventName.RealmBetweenTaskRefresh);
					}
				}
			}
		}), 0);
	}

	public void RequestMultiMotorChallengeReward(int[] ids)
	{
		if (ids == null || ids.Length == 0)
		{
			return;
		}
		RealmBetweenMotorRewardRequest val = RealmBetweenMotorRewardRequest.Create();
		val.TaskIds.AddRange((IEnumerable<int>)ids);
		Net.Instance.Call((ERequestMessageId)27266, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RealmBetweenMotorRewardResponse val2 = (RealmBetweenMotorRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20454);
				}
				else
				{
					ActivityRealmBetweenData realmBetweenData = GetRealmBetweenData();
					if (realmBetweenData != null)
					{
						int[] array = ids;
						foreach (int motorChallengeRewardDone in array)
						{
							realmBetweenData.SetMotorChallengeRewardDone(motorChallengeRewardDone);
						}
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, realmBetweenData.Id);
						EventSystem.Instance.Emit(EEventName.RealmBetweenMotorRefresh);
					}
				}
			}
		}), 0);
	}

	private void TryOpenLevelTipsView(ActivityRealmBetweenData data)
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.RealmBetweenLevelTipsView))
		{
			UiManager.Instance.OpenView(EUiViewName.RealmBetweenLevelTipsView, data);
		}
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityUnlockTipRealmBetweenView);
	}

	public static ActivityRealmBetweenController GetOrCreateInstance()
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
		_Instance = new ActivityRealmBetweenController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRealmBetweenController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
