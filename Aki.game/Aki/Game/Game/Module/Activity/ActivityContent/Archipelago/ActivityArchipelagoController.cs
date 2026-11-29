using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

[Controller(0)]
public class ActivityArchipelagoController : ActivityControllerBase
{
	private static ActivityArchipelagoController? _Instance;

	public static ActivityArchipelagoController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)28382, (Action<IMessage, CallbackStatus>)OnArchipelagoInfoUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28382);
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
		return "UiItem_MapThemeHall40";
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ActivityArchipelagoData archipelagoData = GetArchipelagoData();
		if (archipelagoData == null)
		{
			return;
		}
		ArchipelagoConfig activityConfig = archipelagoData.GetActivityConfig();
		if (activityConfig.ExpItemId == configId)
		{
			if (archipelagoData.CanTravelLevelUp())
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, archipelagoData.Id);
			}
			TryOpenLevelTipsView(archipelagoData);
		}
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewArchipelago();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivityArchipelagoData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public ActivityArchipelagoData? GetArchipelagoData()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)122);
		ActivityArchipelagoData result = null;
		if (currentActivitiesByType != null && currentActivitiesByType.Count > 0)
		{
			result = currentActivitiesByType[0] as ActivityArchipelagoData;
		}
		return result;
	}

	private void OnArchipelagoInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ArchipelagoInfoUpdateNotify val = (ArchipelagoInfoUpdateNotify)msg;
		ActivityArchipelagoData archipelagoData = GetArchipelagoData();
		if (archipelagoData != null)
		{
			if (val.ActivityTask != null)
			{
				archipelagoData.RefreshTravelTaskData(val.ActivityTask);
				EventSystem.Instance.Emit(EEventName.ArchipelagoTaskRefresh);
			}
			if (val.MotorcycleLevel != null)
			{
				archipelagoData.RefreshMotorChallengePlayData(val.MotorcycleLevel);
				EventSystem.Instance.Emit(EEventName.ArchipelagoMotorRefresh);
			}
			if (val.HasUnLockArea)
			{
				archipelagoData.OnNewAreaUnlocked(val.UnLockArea);
				EventSystem.Instance.Emit(EEventName.ArchipelagoTaskRefresh);
			}
			if (val.HasUnLockMonsterId)
			{
				archipelagoData.UnlockPhantom(val.UnLockMonsterId);
			}
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, archipelagoData.Id);
		}
	}

	public void RequestArchipelagoLevelUp(Action<bool>? callback = null)
	{
		ActivityArchipelagoData archipelagoData = GetArchipelagoData();
		if (archipelagoData == null)
		{
			callback?.Invoke(obj: false);
			return;
		}
		ArchipelagoLevelUpRequest val = ArchipelagoLevelUpRequest.Create();
		val.ActivityId = archipelagoData.Id;
		Net.Instance.Call((ERequestMessageId)29586, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			ArchipelagoLevelUpResponse val2 = (ArchipelagoLevelUpResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23697);
				callback?.Invoke(obj: false);
			}
			else
			{
				ActivityArchipelagoData archipelagoData2 = GetArchipelagoData();
				if (archipelagoData2 == null)
				{
					callback?.Invoke(obj: false);
				}
				else
				{
					archipelagoData2.TravelLevel++;
					callback?.Invoke(obj: true);
					archipelagoData2.RefreshActivityRedDotState();
					TryOpenLevelTipsView(archipelagoData2);
				}
			}
		}), 0);
	}

	public void RequestMultiArchipelagoTaskReward(int[] ids)
	{
		if (ids == null || ids.Length == 0)
		{
			return;
		}
		ActivityArchipelagoData archipelagoData = GetArchipelagoData();
		if (archipelagoData == null)
		{
			return;
		}
		ArchipelagoTaskRewardRequest val = ArchipelagoTaskRewardRequest.Create();
		val.ActivityId = archipelagoData.Id;
		val.TaskIds.AddRange((IEnumerable<int>)ids);
		Net.Instance.Call((ERequestMessageId)23645, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ArchipelagoTaskRewardResponse val2 = (ArchipelagoTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23847);
				}
				else
				{
					ActivityArchipelagoData archipelagoData2 = GetArchipelagoData();
					if (archipelagoData2 != null)
					{
						int[] array = ids;
						foreach (int travelTaskDataDone in array)
						{
							archipelagoData2.SetTravelTaskDataDone(travelTaskDataDone);
						}
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, archipelagoData2.Id);
						EventSystem.Instance.Emit(EEventName.ArchipelagoTaskRefresh);
					}
				}
			}
		}), 0);
	}

	public void RequestTakeTaskFinalReward()
	{
		ActivityArchipelagoData archipelagoData = GetArchipelagoData();
		if (archipelagoData == null)
		{
			return;
		}
		ArchipelagoFullRewardRequest val = ArchipelagoFullRewardRequest.Create();
		val.ActivityId = archipelagoData.Id;
		Net.Instance.Call((ERequestMessageId)17185, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ArchipelagoFullRewardResponse val2 = (ArchipelagoFullRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28773);
				}
				else
				{
					ActivityArchipelagoData archipelagoData2 = GetArchipelagoData();
					if (archipelagoData2 != null)
					{
						archipelagoData2.TaskFinalRewardData.IsReceived = true;
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, archipelagoData2.Id);
						EventSystem.Instance.Emit(EEventName.ArchipelagoTaskRefresh);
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
		ActivityArchipelagoData archipelagoData = GetArchipelagoData();
		if (archipelagoData == null)
		{
			return;
		}
		ArchipelagoMotorRewardRequest val = ArchipelagoMotorRewardRequest.Create();
		val.ActivityId = archipelagoData.Id;
		val.TaskIds.AddRange((IEnumerable<int>)ids);
		Net.Instance.Call((ERequestMessageId)19287, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ArchipelagoMotorRewardResponse val2 = (ArchipelagoMotorRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15637);
				}
				else
				{
					ActivityArchipelagoData archipelagoData2 = GetArchipelagoData();
					if (archipelagoData2 != null)
					{
						int[] array = ids;
						foreach (int motorChallengeRewardDone in array)
						{
							archipelagoData2.SetMotorChallengeRewardDone(motorChallengeRewardDone);
						}
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, archipelagoData2.Id);
						EventSystem.Instance.Emit(EEventName.ArchipelagoMotorRefresh);
					}
				}
			}
		}), 0);
	}

	private void TryOpenLevelTipsView(ActivityArchipelagoData data)
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.ArchipelagoLevelTipsView))
		{
			UiManager.Instance.OpenView(EUiViewName.ArchipelagoLevelTipsView, data);
		}
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityUnlockTipArchipelagoView);
	}

	public static ActivityArchipelagoController GetOrCreateInstance()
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
		_Instance = new ActivityArchipelagoController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityArchipelagoController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
