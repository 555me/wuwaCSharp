using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopActivityController : ActivityControllerBase
{
	private CoopUpGrateViewParams? CoopUpGrateViewOpenParam;

	private static CoopActivityController? _Instance;

	public static CoopActivityController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)27573, (Action<IMessage, CallbackStatus>)OnCoopActivityUpdate);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)27573);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
		CoopActivityData param = data as CoopActivityData;
		UiManager.Instance.OpenView(EUiViewName.CoopEntranceView, param);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)TryShowCoopUpGrateView);
		EventSystem.Instance.Add(EEventName.ShowFloatTips, (Action)TryShowCoopUpGrateView);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)TryShowCoopUpGrateView);
		EventSystem.Instance.Remove(EEventName.ShowFloatTips, (Action)TryShowCoopUpGrateView);
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityCoopMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new CoopActivityView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new CoopActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	private void OnCoopActivityUpdate(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		CoopRoleInfoUpdateNotify val = (CoopRoleInfoUpdateNotify)msg;
		CoopActivityData coopActivityData = ActivityModel.Instance?.GetActivityById(val.ActivityId) as CoopActivityData;
		if (val.CoopRoleInfo != null && coopActivityData?.UpdateOneRoleData(val.CoopRoleInfo) == true && !UiManager.Instance.IsViewOpen(EUiViewName.CoopUpGrateView))
		{
			int coopRoleId = val.CoopRoleInfo.CoopRoleId;
			int roleCurCoopLevel = coopActivityData.GetRoleCurCoopLevel(coopRoleId);
			CoopUpGrateViewParams coopUpGrateViewParams = new CoopUpGrateViewParams
			{
				ActivityData = coopActivityData,
				RoleId = coopRoleId,
				PreLevel = roleCurCoopLevel - 1,
				NextLevel = roleCurCoopLevel,
				IsMaxLevel = coopActivityData.IsRoleCurCoopLevelMax(coopRoleId),
				IsNew = (roleCurCoopLevel == 1)
			};
			if (UiModel.Instance.IsInMainView)
			{
				UiManager.Instance.OpenView(EUiViewName.CoopUpGrateView, coopUpGrateViewParams);
			}
			else
			{
				CoopUpGrateViewOpenParam = coopUpGrateViewParams;
			}
		}
		if (val.CoopTaskCompleteInfo != null)
		{
			coopActivityData?.UpdateOneRoleLevelSubConditionData(val.CoopTaskCompleteInfo);
		}
		if (val.PreCompleteId != 0)
		{
			coopActivityData?.UpdatePreCompleteLevelIdSet(new List<int> { val.PreCompleteId });
		}
		EventSystem.Instance.Emit(EEventName.OnCoopLevelUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, coopActivityData.Id);
	}

	public void RequestCoopRoleReward(CoopActivityData data, int roleId)
	{
		CoopRoleRewardRequest val = CoopRoleRewardRequest.Create();
		val.CoopId = roleId;
		Net.Instance.Call((ERequestMessageId)25686, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			CoopRoleRewardResponse val2 = (CoopRoleRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25354);
				}
				else
				{
					data.UpdateCoopRoleReward(roleId);
					EventSystem.Instance.Emit(EEventName.OnCoopLevelUpdate);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, data.Id);
				}
			}
		}), 0);
	}

	public void RequestCoopSpReward(CoopActivityData data)
	{
		CoopSpRewardRequest val = CoopSpRewardRequest.Create();
		List<int> rewardIds = new List<int>();
		foreach (CoopSpRewardData coopSpRewardData in data.CoopSpRewardDataList)
		{
			if (coopSpRewardData.State == ECoopSpRewardState.Reward)
			{
				rewardIds.Add(coopSpRewardData.Id);
			}
		}
		val.RewardIds.AddRange((IEnumerable<int>)rewardIds);
		Net.Instance.Call((ERequestMessageId)22261, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			CoopSpRewardResponse val2 = (CoopSpRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19720);
				}
				else
				{
					data.UpdateCoopSpRewardClaimed(rewardIds);
					EventSystem.Instance.Emit(EEventName.OnCoopSpUpdate);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, data.Id);
				}
			}
		}), 0);
	}

	private void TryShowCoopUpGrateView()
	{
		if (CoopUpGrateViewOpenParam != null)
		{
			UiManager.Instance.OpenView(EUiViewName.CoopUpGrateView, CoopUpGrateViewOpenParam);
			CoopUpGrateViewOpenParam = null;
		}
	}

	public static CoopActivityController GetOrCreateInstance()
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
		_Instance = new CoopActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CoopActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
