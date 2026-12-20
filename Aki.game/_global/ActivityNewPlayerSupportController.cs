using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using Google.Protobuf.Collections;

[Controller(0)]
public class ActivityNewPlayerSupportController : ActivityControllerBase
{
	private ActivityNewPlayerSupportData? ActivityDataInternal;

	private readonly Dictionary<ENewPlayerSupportStartCondition, bool> ActivityStartConditionMap = new Dictionary<ENewPlayerSupportStartCondition, bool>();

	private static ActivityNewPlayerSupportController? _Instance;

	public ActivityNewPlayerSupportData? ActivityData => ActivityDataInternal;

	public static ActivityNewPlayerSupportController Instance => _Instance;

	protected override bool OnInit()
	{
		bool flag = false;
		ActivityStartConditionMap[ENewPlayerSupportStartCondition.UnForbidStart] = !flag;
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.OnActivityNewPlayerSupportInfoUpdate, (Action)OnActivityInfoUpdate);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.OnActivityNewPlayerSupportInfoUpdate, (Action)OnActivityInfoUpdate);
	}

	protected override bool OnClear()
	{
		ActivityStartConditionMap.Clear();
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)25803, (Action<IMessage, CallbackStatus>)OnTaskUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)26823, (Action<IMessage, CallbackStatus>)OnTrialRoleUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25803);
		Net.Instance.UnRegister((ENotifyMessageId)26823);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_BeginnerSupportGuideView";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityNewPlayerSupportSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityDataInternal = new ActivityNewPlayerSupportData();
		return ActivityDataInternal;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		EUiViewName[] array = new EUiViewName[1] { EUiViewName.ActivityNewPlayerSupportTrialRoleView };
		foreach (EUiViewName viewName in array)
		{
			if (UiManager.Instance.IsViewOpen(viewName))
			{
				return true;
			}
		}
		return false;
	}

	private void OnTaskUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		NewPlayerSupportActivityTaskUpdateNotify val = (NewPlayerSupportActivityTaskUpdateNotify)msg;
		if (ActivityDataInternal != null)
		{
			ActivityDataInternal.UpdateTaskData(val.ConditionTasks);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityDataInternal.Id);
		}
		EventSystem.Instance.Emit(EEventName.OnActivityNewPlayerSupportTaskUpdate);
	}

	private void OnTrialRoleUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		NewPlayerSupportActivityTrialRoleUpdateNotify val = (NewPlayerSupportActivityTrialRoleUpdateNotify)msg;
		RepeatedField<int> trialRoleId = val.TrialRoleId;
		roleInfo curUseRoleInfo = val.CurUseRoleInfo;
		foreach (int item in trialRoleId)
		{
			if (curUseRoleInfo != null && curUseRoleInfo.RoleId == item)
			{
				UpdateActivatedTrialRoleInternal(item, curUseRoleInfo);
			}
			else
			{
				UpdateActivatedTrialRoleInternal(item);
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityDataInternal.Id);
	}

	private void OnWorldDone()
	{
		ActivityStartConditionMap[ENewPlayerSupportStartCondition.WorldDone] = true;
		CheckIsStart();
	}

	private void OnActivityInfoUpdate()
	{
		bool worldDone = GameModeModel.Instance.WorldDone;
		ActivityStartConditionMap[ENewPlayerSupportStartCondition.WorldDone] = worldDone;
		bool value = ActivityDataInternal?.IsActivityFirstShow ?? false;
		ActivityStartConditionMap[ENewPlayerSupportStartCondition.FirstShow] = value;
		CheckIsStart(isInstantly: true);
	}

	private void CheckIsStart(bool isInstantly = false)
	{
		if (!PublicUtil.Instance.GetIsSilentLogin())
		{
			ActivityNewPlayerSupportData? activityDataInternal = ActivityDataInternal;
			if (activityDataInternal == null || !activityDataInternal.AlreadyStartView)
			{
				bool flag = true;
				foreach (ENewPlayerSupportStartCondition value2 in Enum.GetValues(typeof(ENewPlayerSupportStartCondition)))
				{
					if (!(ActivityStartConditionMap.TryGetValue(value2, out var value) & value))
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					ResetCondition();
					return;
				}
				SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.NewPlayerSupport, ESplashScreenType.Config, () =>
				{
					UiManager.Instance.OpenView(EUiViewName.ActivityNewPlayerSupportStartupView);
				});
				SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask, isInstantly);
				return;
			}
		}
		ResetCondition();
	}

	private void ResetCondition()
	{
		ActivityStartConditionMap[ENewPlayerSupportStartCondition.WorldDone] = false;
	}

	public void RequestRewardTask(int taskId, bool receiveAll = false)
	{
		List<int> taskIds;
		if (receiveAll)
		{
			taskIds = ActivityData?.GetCanReceiveTaskIdList() ?? new List<int>();
		}
		else
		{
			taskIds = new List<int> { taskId };
		}
		if (taskIds == null || taskIds.Count <= 0)
		{
			return;
		}
		NewPlayerSupportRewardTaskRequest val = NewPlayerSupportRewardTaskRequest.Create();
		val.TaskIds.AddRange((IEnumerable<int>)taskIds);
		Net.Instance.Call((ERequestMessageId)24366, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? __) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			NewPlayerSupportRewardTaskResponse val2 = (NewPlayerSupportRewardTaskResponse)msg;
			if ((int)val2.Code != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 20001);
			}
			else
			{
				Dictionary<int, RewardItemData> dictionary = new Dictionary<int, RewardItemData>();
				foreach (int item in taskIds)
				{
					ActivityNewPlayerSupportTaskData? taskData = ActivityDataInternal.GetTaskData(item);
					taskData.SetTaskStatus((ConditionTaskState)2);
					foreach (TItem reward in taskData.GetRewardList())
					{
						int itemId = reward.ItemData.ItemId;
						int count = reward.Count;
						int incId = reward.ItemData.IncId;
						if (dictionary.TryGetValue(itemId, out var value))
						{
							value.Count += count;
						}
						else
						{
							dictionary[itemId] = new RewardItemData(itemId, count, incId);
						}
					}
				}
				List<RewardItemData> list = new List<RewardItemData>();
				foreach (RewardItemData value2 in dictionary.Values)
				{
					list.Add(value2);
				}
				EventSystem.Instance.Emit(EEventName.OnActivityNewPlayerSupportTaskUpdate);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityDataInternal.Id);
				RepeatedField<int> roleId = val2.RoleId;
				foreach (int item2 in roleId)
				{
					UpdateActivatedTrialRoleInternal(item2);
				}
				OpenRewardView(list, new List<int>((IEnumerable<int>)roleId));
			}
		}), 0);
	}

	public void RequestTrialRoleLvUp(int trialRoleId)
	{
		NewPlayerSupportTrialRoleLvUpRequest val = NewPlayerSupportTrialRoleLvUpRequest.Create();
		val.TrialRoleId = trialRoleId;
		Net.Instance.Call((ERequestMessageId)18334, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? __) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			NewPlayerSupportTrialRoleLvUpResponse val2 = (NewPlayerSupportTrialRoleLvUpResponse)msg;
			if ((int)val2.Code != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 18247);
			}
			else
			{
				UpdateActivatedTrialRoleInternal(val2.RoleId, val2.CurUseRoleInfo);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityData.Id);
			}
		}), 0);
	}

	public void RequestSetCurUseTrialRole(int trialRoleId, Action<int>? callback)
	{
		if (RoleUtils.GetTrialRoleType(trialRoleId) != ETrialRoleType.NewbieSupportTrial)
		{
			return;
		}
		NewPlayerSupportSetCurUseTrialRoleRequest val = NewPlayerSupportSetCurUseTrialRoleRequest.Create();
		val.TrialRoleId = trialRoleId;
		Net.Instance.Call((ERequestMessageId)23414, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? __) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			NewPlayerSupportSetCurUseTrialRoleResponse val2 = (NewPlayerSupportSetCurUseTrialRoleResponse)msg;
			if ((int)val2.Code != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 20183);
			}
			else
			{
				int roleId = val2.RoleId;
				ActivityData?.UpdateCurUseTrialRole(roleId, val2.CurUseRoleInfo);
				callback?.Invoke(roleId);
				EventSystem.Instance.Emit(EEventName.OnActivityNewPlayerSupportCurTrialRoleChange, roleId);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityDataInternal.Id);
			}
		}), 0);
	}

	public void OpenTrialRoleView(int? selectedGroupId = null)
	{
		NewPlayerSupportTrialRoleViewModel newPlayerSupportTrialRoleViewModel = new NewPlayerSupportTrialRoleViewModel(ETrialRoleType.NewbieSupportTrial, ConfigCommonParamById.GetStringConfig("NewPlayerSupportTrialRoleIcon"), ConfigCommonParamById.GetStringConfig("NewPlayerSupportTrialRoleTitle"), 465, selectedGroupId);
		newPlayerSupportTrialRoleViewModel.SetRequestTrialRoleLvUpFunc(RequestTrialRoleLvUp);
		newPlayerSupportTrialRoleViewModel.SetRequestSetCurUseTrialRoleFunc(RequestSetCurUseTrialRole);
		Dictionary<int, string> trialRoleUnlockDesc = ActivityNewPlayerSupportConfig.Instance.GetTrialRoleUnlockDesc(ActivityData.Id);
		newPlayerSupportTrialRoleViewModel.SetTrialRoleGroupUnlockDesc(trialRoleUnlockDesc);
		ActivityData.SaveTrailRoleEntranceRedDot(value: false);
		UiManager.Instance.OpenView(EUiViewName.ActivityNewPlayerSupportTrialRoleView, newPlayerSupportTrialRoleViewModel);
	}

	public void OpenRewardView(List<RewardItemData> rewardDataList, List<int> trialRoleList)
	{
		RewardData<ICommonRewardInfo> rewardData = ItemRewardModel.Instance.RefreshCommonRewardDataFromConfig(1009, EUiViewName.ActivityNewPlayerSupportRewardView, rewardDataList);
		if (rewardData != null)
		{
			ActivityNewPlayerSupportRewardViewParam param = new ActivityNewPlayerSupportRewardViewParam
			{
				RewardData = rewardData,
				TrialRoleList = trialRoleList
			};
			UiManager.Instance.OpenView(EUiViewName.ActivityNewPlayerSupportRewardView, param);
		}
	}

	private void UpdateActivatedTrialRoleInternal(int roleId, roleInfo? trialRoleInfo = null)
	{
		int? trialRoleGroupId = TrialRoleConfig.Instance.GetTrialRoleGroupId(roleId);
		if (TrialRoleModel.Instance.GetDataByGroupId(trialRoleGroupId.Value).IsLocked())
		{
			ActivityData.SaveTrailRoleEntranceRedDot(value: true);
		}
		ActivityData.UpdateActivatedTrialRole(roleId, trialRoleInfo);
	}

	public void NotifyRedDotRefresh()
	{
		if (ActivityDataInternal != null)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityDataInternal.Id);
		}
	}

	public void SetForbidActivityStart(bool isForbid)
	{
	}

	public static ActivityNewPlayerSupportController GetOrCreateInstance()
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
		_Instance = new ActivityNewPlayerSupportController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityNewPlayerSupportController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
