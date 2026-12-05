using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.FlagChallenge;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Google.Protobuf;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.FlagChallenge;

[Controller(0)]
public class FlagChallengeController : UiControllerBase
{
	private static FlagChallengeController? _Instance;

	public static FlagChallengeController Instance => _Instance;

	protected override void OnAddEvents()
	{
		Net.Instance.Register((ENotifyMessageId)28118, (Action<IMessage, CallbackStatus>)OnTaskInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)27954, (Action<IMessage, CallbackStatus>)OnLevelInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)22966, (Action<IMessage, CallbackStatus>)OnStrongholdInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)25423, (Action<IMessage, CallbackStatus>)OnPerRoleLevelNotify);
		Net.Instance.Register((ENotifyMessageId)27289, (Action<IMessage, CallbackStatus>)UnlockTeleporterNotify);
	}

	protected override void OnRemoveEvents()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28118);
		Net.Instance.UnRegister((ENotifyMessageId)27954);
		Net.Instance.UnRegister((ENotifyMessageId)22966);
		Net.Instance.UnRegister((ENotifyMessageId)25423);
		Net.Instance.UnRegister((ENotifyMessageId)27289);
	}

	public void RequestFlagChallengeReward(int activityId, List<int> taskIds)
	{
		FlagChallengeRewardRequest val = FlagChallengeRewardRequest.Create();
		val.ActivityId = activityId;
		val.FlagChallengeTaskIds.AddRange((IEnumerable<int>)taskIds);
		Net.Instance.Call((ERequestMessageId)19079, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FlagChallengeRewardResponse val2 = (FlagChallengeRewardResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20586);
			}
		}), 0);
	}

	public void RequestChallenge(int instId, int strongholdId, List<int> roleIdList)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		FlagChallengeCtx val = FlagChallengeCtx.Create();
		val.FlagStrongholdId = strongholdId;
		InstanceDungeonModel.Instance.InstanceEnterContentText.FlagChallengeCtx = val;
		UniTaskExtensions.Forget<bool>(InstanceDungeonController.Instance.PrewarTeamFightRequest(instId, roleIdList));
	}

	private void OnTaskInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<ConditionTask> conditionTasks = ((FlagChallengeTaskInfoUpdateNotify)msg).ConditionTasks;
		FlagChallengeModel.Instance.UpdateTaskData((IList<ConditionTask>)conditionTasks);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (ConditionTask item in conditionTasks)
		{
			Nullable taskConfig = FlagChallengeConfig.Instance.GetTaskConfig(item.Id);
			if (taskConfig.HasValue)
			{
				FlagChallengeTask value = taskConfig.Value;
				hashSet.Add(value.ActivityId);
			}
		}
		foreach (int item2 in hashSet)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, item2);
			EventSystem.Instance.Emit(EEventName.OnFlagChallengeTaskUpdate, item2);
		}
	}

	private void OnLevelInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FlagChallengeLevelInfoUpdateNotify val = (FlagChallengeLevelInfoUpdateNotify)msg;
		FlagChallengeModel.Instance.UpdateLevelData((IList<FlagChallengeLevelInfo>)val.FlagChallengeLevelInfo);
		EventSystem.Instance.Emit(EEventName.OnFlagChallengeUpdateLevelData);
	}

	private void OnStrongholdInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FlagStrongholdInfoUpdateNotify val = (FlagStrongholdInfoUpdateNotify)msg;
		FlagChallengeModel instance = FlagChallengeModel.Instance;
		List<int> list = new List<int>();
		foreach (FlagStrongholdInfo item in val.FlagStrongholdInfo)
		{
			FlagChallengeStrongholdData strongholdData = instance.GetStrongholdData(item.Id);
			if (strongholdData != null && !strongholdData.IsPass && item.IsPass)
			{
				list.Add(strongholdData.Id);
			}
		}
		instance.UpdateStrongholdData((IList<FlagStrongholdInfo>)val.FlagStrongholdInfo);
		foreach (int item2 in list)
		{
			int strongholdActivityId = FlagChallengeUtils.GetStrongholdActivityId(item2);
			FlagChallengeData? flagChallengeData = instance.GetFlagChallengeData(strongholdActivityId);
			FlagChallengeStrongholdData strongholdData2 = flagChallengeData.GetStrongholdData(item2);
			if (!flagChallengeData.IsAreaAllBossStrongholdPass(strongholdData2.StrongholdConfig.AreaId) || strongholdData2.IsBossStronghold())
			{
				EventSystem.Instance.Emit(EEventName.OnFlagChallengeStrongholdOccupied, item2);
			}
		}
	}

	private void OnPerRoleLevelNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FlagChallengePerRoleLevelNotify val = (FlagChallengePerRoleLevelNotify)msg;
		FlagChallengeRoleLevelInfo flagChallengeRoleLevelInfo = val.FlagChallengeRoleLevelInfo;
		if (flagChallengeRoleLevelInfo != null)
		{
			FlagChallengeModel.Instance.UpdateRoleLevelData(val.ActivityId, flagChallengeRoleLevelInfo);
			EventSystem.Instance.Emit(EEventName.OnFlagChallengeFixedRoleLevelUpdate, val.ActivityId, flagChallengeRoleLevelInfo.PerLevel, flagChallengeRoleLevelInfo.PerExp);
		}
	}

	private void UnlockTeleporterNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<int> teleporterId = ((FlagChallengeUnlockTeleporterNotify)msg).TeleporterId;
		FlagChallengeModel.Instance.UpdateTeleportData((IList<int>)teleporterId);
	}

	public void OpenFlagChallengeMainView(int activityId, int? levelId = null)
	{
		ActivityFlagChallengeData param = ActivityModel.Instance.GetActivityById(activityId) as ActivityFlagChallengeData;
		if (levelId.HasValue)
		{
			FlagChallengeModel.Instance.GetFlagChallengeData(activityId)?.SetMainViewSelectLevelId(levelId.Value);
		}
		UiManager.Instance.OpenView(EUiViewName.FlagChallengeMainView, param);
	}

	public void OpenFlagChallengeTaskView(int activityId)
	{
		UiManager.Instance.OpenView(EUiViewName.FlagChallengeRewardView, activityId);
	}

	public void OpenFlagChallengeSelectRoleView(int activityId, int levelId, int strongholdId)
	{
		FlagChallengeSelectRoleViewParams param = new FlagChallengeSelectRoleViewParams
		{
			ActivityId = activityId,
			LevelId = levelId,
			StrongholdId = strongholdId
		};
		UiManager.Instance.OpenView(EUiViewName.FlagChallengeSelectRoleView, param);
	}

	public void OpenFlagChallengeAreaDetailView(int activityId, int levelId, int areaId, int? strongholdId = null)
	{
		FlagChallengeAreaDetailViewParams param = new FlagChallengeAreaDetailViewParams
		{
			ActivityId = activityId,
			LevelId = levelId,
			AreaId = areaId,
			StrongholdId = strongholdId
		};
		UiManager.Instance.OpenView(EUiViewName.FlagChallengeAreaDetailView, param);
	}

	public void OpenFlagChallengeBuffView(int activityId, int? selectBuffId = null)
	{
		FlagChallengeBuffViewParams param = new FlagChallengeBuffViewParams
		{
			ActivityId = activityId,
			BuffId = selectBuffId
		};
		UiManager.Instance.OpenView(EUiViewName.FlagChallengeBuffView, param);
	}

	public void OpenBuffActiveTipsView(int activityId)
	{
		FlagChallengeBuffActiveTipsParams param = new FlagChallengeBuffActiveTipsParams
		{
			ActivityId = activityId
		};
		UiManager.Instance.OpenView(EUiViewName.FlagChallengeBuffActiveTips, param);
	}

	public static FlagChallengeController GetOrCreateInstance()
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
		_Instance = new FlagChallengeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FlagChallengeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
