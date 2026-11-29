using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.RoleSkinTrial;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.ItemReward;
using Cysharp.Threading.Tasks;
using Google.Protobuf;

[Controller(0)]
public class RoleSkinTrialController : ActivityControllerBase
{
	[StaticVariableRuleIgnore]
	private static bool SkinTrailState;

	public int CurrentActivityId;

	private static RoleSkinTrialController? _Instance;

	public static RoleSkinTrialController Instance => _Instance;

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new RoleSkinTrialData();
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new RoleSkinTrialSubView();
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityRoleSkinOntrial";
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)17580, (Action<IMessage, CallbackStatus>)OnRoleSkinTrialSettleNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17580);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
	}

	private void OnWorldDone()
	{
		if (!SkinTrailState || GameModeController.Instance.IsInInstance())
		{
			return;
		}
		List<ActivityBaseData> activitiesByType = ActivityModel.Instance.GetActivitiesByType(35);
		SkinTrailState = false;
		foreach (ActivityBaseData item in activitiesByType)
		{
			if (item is RoleSkinTrialData { TrialState: not false } roleSkinTrialData)
			{
				roleSkinTrialData.TrialState = false;
				ActivityController.Instance.OpenActivityById(item.Id);
				break;
			}
		}
	}

	public static bool CheckIfInRoleSkinTrialInstance()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (!config.HasValue)
		{
			return false;
		}
		InstanceDungeon value = config.Value;
		return value.InstSubType == 26;
	}

	private void OnRoleSkinTrialSettleNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		RoleSkinTrialSettleNotify val = (RoleSkinTrialSettleNotify)msg;
		if ((int)val.ErrorCode > 0)
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 17580);
			RewardExploreConfirmButtonData item = new RewardExploreConfirmButtonData
			{
				ButtonTextId = "ConfirmBox_250_ButtonText_0",
				DescriptionTextId = null,
				IsTimeDownCloseView = false,
				IsClickedCloseView = true,
				OnClickedCallback = OnClickQuit
			};
			ItemRewardController.Instance.OpenExploreRewardView(3023, isSuccess: false, null, null, null, new List<IRewardExploreConfirmButton> { item });
		}
		static void OnClickQuit(int num)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
		}
	}

	public static void RequestRoleSkinTrailInstanceReward(int activityId, int id)
	{
		TrialRoleSkinRewardRequest val = TrialRoleSkinRewardRequest.Create();
		val.RoleSkinTrialInfoId = id;
		Net.Instance.Call((ERequestMessageId)16955, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			TrialRoleSkinRewardResponse val2 = (TrialRoleSkinRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16955);
				}
				if (ActivityModel.Instance.GetActivityById(activityId) is RoleSkinTrialData roleSkinTrialData)
				{
					roleSkinTrialData.FinishRewardById(id);
					Log.Instance.Info((ELogModule)202, (ELogAuthor)28, "[角色皮肤试用活动]试用副本奖励领取成功", new ReadOnlySpan<(string, object)>(("id", (object)id)));
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
				}
			}
		}), 0);
	}

	public static void EnterRoleTrialDungeonDirectly(int instanceId, int activityId, int id)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityModel.Instance.GetActivityById(activityId) is RoleSkinTrialData roleSkinTrialData)
		{
			roleSkinTrialData.TrialState = true;
			RoleSkinTrialEnterCtx roleSkinTrialEnterCtx = new RoleSkinTrialEnterCtx
			{
				ActivityId = activityId,
				RoleSkinTrialInfoId = id
			};
			SkinTrailState = true;
			InstanceDungeonModel.Instance.InstanceEnterContentText.RoleSkinTrialEnterCtx = roleSkinTrialEnterCtx;
			InstanceDungeonController.Instance.PrewarTeamFightRequest(instanceId, new List<int>());
		}
	}

	public static void RequestRoleSkinTrialUiEndPush()
	{
		RoleTrialUiEndPush val = RoleTrialUiEndPush.Create();
		Net.Instance.Send((EPushMessageId)16317, (IMessage)(object)val);
	}

	public static RoleSkinTrialController GetOrCreateInstance()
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
		_Instance = new RoleSkinTrialController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleSkinTrialController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
