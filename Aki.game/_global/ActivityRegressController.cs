using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

[Controller(0)]
public class ActivityRegressController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewTrialRoleGetNightmarePhantomInstInfoRequest_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					NewTrialRoleGetNightmarePhantomInstInfoRequest val = NewTrialRoleGetNightmarePhantomInstInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)27788, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CNewTrialRoleGetNightmarePhantomInstInfoRequest_003Ed__31>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				NewTrialRoleGetNightmarePhantomInstInfoResponse val3 = (NewTrialRoleGetNightmarePhantomInstInfoResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.Code != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.Code, (EResponseMessageId)21077);
					}
					else
					{
						ActivityRegressModel.Instance.SaveInsIdList = new List<int>((IEnumerable<int>)val3.SaveInsIdList);
						ActivityRegressModel.Instance.NightmarePhantomInstInfoMap.Clear();
						IEnumerator<NightmarePhantomInstInfo> enumerator = val3.InsInfoList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								NightmarePhantomInstInfo current = enumerator.Current;
								ActivityRegressModel.Instance.NightmarePhantomInstInfoMap[current.InsId] = current.KillNum;
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestGachaInfo_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Expected Obj, but got Unknown
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					GachaInfoRequest val = GachaInfoRequest.Create();
					val.Language = LanguageSystem.Instance.GetLanguageDefineByCode(LanguageSystem.Instance.PackageLanguage).LanguageType;
					val2 = Net.Instance.CallAsync((ERequestMessageId)24769, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestGachaInfo_003Ed__19>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				GachaInfoResponse val3 = (GachaInfoResponse)val2.GetResult();
				if (val3 == null)
				{
					Log.Instance.Error((ELogModule)245, (ELogAuthor)64, "回流活动->ActivityRegressController.RequestGachaInfo 请求抽卡数据失败", default(ReadOnlySpan<(string, object)>));
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)24599);
				}
				else
				{
					GachaModel.Instance.InitGachaInfoMap((IReadOnlyList<GachaInfo>)val3.GachaInfos);
					GachaModel.Instance.TodayResultCount = val3.DailyTotalLeftTimes;
					GachaModel.Instance.RecordId = val3.RecordId;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int BP_REMINDER_INTERVAL = 5;

	private readonly Dictionary<ERecallStartCondition, bool> ActivityStartConditionMap = new Dictionary<ERecallStartCondition, bool>();

	private static ActivityRegressController? _Instance;

	public static ActivityRegressController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.RecallActivityInfoUpdate, (Action)OnActivityUpdate);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnInventoryUpdate);
		EventSystem.Instance.Add<PayItemSuccess>(EEventName.OnPayItemSuccess, OnPayItemSuccess);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.RecallActivityInfoUpdate, (Action)OnActivityUpdate);
		EventSystem.Instance.Remove<int, int>(EEventName.OnCommonItemCountAnyChange, OnInventoryUpdate);
		EventSystem.Instance.Remove<PayItemSuccess>(EEventName.OnPayItemSuccess, OnPayItemSuccess);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)26198, (Action<IMessage, CallbackStatus>)RegressActivityTrialRoleUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)17684, (Action<IMessage, CallbackStatus>)RegressTrialRoleUnlockNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)26198);
		Net.Instance.UnRegister((ENotifyMessageId)17684);
	}

	protected override bool OnClear()
	{
		ActivityStartConditionMap.Clear();
		return true;
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_CircumfluenceMain30";
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityRegressModel.Instance.ActivityId = data.Id;
		return new ActivityRegressData();
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityRegress30MainView();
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

	public void RequestClaimSignReward(int rewardId)
	{
		RegressTaskRewardRequest(rewardId, (RegressTaskTypeEnum)2);
	}

	public void RequestClaimQuestionnaireReward(ERegressQuestionnaireType type)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable regressQuestionnaireConfig = ActivityRegressConfig.Instance.GetRegressQuestionnaireConfig(type);
		if (regressQuestionnaireConfig.HasValue)
		{
			RegressInvestigation value = regressQuestionnaireConfig.Value;
			RegressTaskRewardRequest(value.Id, (RegressTaskTypeEnum)1);
		}
	}

	public void RequestClaimScoreReward(List<int> rewardIds)
	{
		int activityId = ActivityRegressModel.Instance.ActivityId;
		RegressBonusRequest val = RegressBonusRequest.Create();
		val.Ids.AddRange((IEnumerable<int>)rewardIds);
		val.ActivityId = activityId;
		Net.Instance.Call((ERequestMessageId)28051, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)Response, 0);
		void Response(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RegressBonusResponse val2 = (RegressBonusResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)29120);
				}
				else
				{
					ActivityRegressModel.Instance.ActivityData.SetRegressScoreRewardReached(rewardIds);
					EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityRegressModel.Instance.ActivityId);
				}
			}
		}
	}

	public void RequestClaimTaskReward(int taskId)
	{
		RegressTaskRewardRequest(taskId, (RegressTaskTypeEnum)0);
	}

	private void RegressTaskRewardRequest(int taskId, RegressTaskTypeEnum rewardType)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		int activityId = ActivityRegressModel.Instance.ActivityId;
		RegressTaskRequest val = RegressTaskRequest.Create();
		val.ActivityId = activityId;
		val.RewardType = rewardType;
		val.TaskId = taskId;
		Net.Instance.Call((ERequestMessageId)16957, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			Response((RegressTaskResponse)msg, status);
		}), 0);
		static void Response(RegressTaskResponse? response, CallbackStatus? _)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if (response != null)
			{
				if ((int)response.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, (EResponseMessageId)27111);
				}
				EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
			}
		}
	}

	public void RequestClaimAllTaskReward()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		List<RegressQuest> list = ActivityRegressModel.Instance.ActivityData.GetRegressTaskListByType(ERegressTaskType.Constant) ?? new List<RegressQuest>();
		List<RegressQuest> regressTaskListByType = ActivityRegressModel.Instance.ActivityData.GetRegressTaskListByType(ERegressTaskType.Daily);
		if (regressTaskListByType != null)
		{
			list.AddRange(regressTaskListByType);
		}
		List<RegressQuest> regressTaskListByType2 = ActivityRegressModel.Instance.ActivityData.GetRegressTaskListByType(ERegressTaskType.Once);
		if (regressTaskListByType2 != null)
		{
			list.AddRange(regressTaskListByType2);
		}
		List<int> list2 = new List<int>();
		for (int i = 0; i < list.Count; i++)
		{
			RegressQuest val = list[i];
			int id = val.Id;
			if (ActivityRegressModel.Instance.ActivityData.GetTaskRewardState(id) == ERegressRewardState.Reached)
			{
				list2.Add(id);
			}
		}
		if (list2.Count != 0)
		{
			int activityId = ActivityRegressModel.Instance.ActivityId;
			RegressRepeatedTaskRequest val2 = RegressRepeatedTaskRequest.Create();
			val2.ActivityId = activityId;
			val2.TaskId.AddRange((IEnumerable<int>)list2);
			Net.Instance.Call((ERequestMessageId)28721, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected Obj, but got Unknown
				Response((RegressRepeatedTaskResponse)msg, status);
			}), 0);
		}
		static void Response(RegressRepeatedTaskResponse? response, CallbackStatus? _)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if (response != null)
			{
				if ((int)response.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, (EResponseMessageId)24405);
				}
				EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRequestGachaInfo_003Ed__19))]
	public UniTask RequestGachaInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestGachaInfo_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestGachaInfo_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RegressSetCurUseTrialRoleRequest(int roleId, Action<int> callback)
	{
		RegressSetCurUseTrialRoleRequest val = RegressSetCurUseTrialRoleRequest.Create();
		val.TrialRoleId = roleId;
		Net.Instance.Call((ERequestMessageId)25834, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected Obj, but got Unknown
			Response((RegressSetCurUseTrialRoleResponse)msg, status);
		}), 0);
		void Response(RegressSetCurUseTrialRoleResponse? response, CallbackStatus? _)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if (response != null)
			{
				if ((int)response.Code != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(response.Code, (EResponseMessageId)24405);
				}
				ActivityRegressModel.Instance.ActivityData.CurrentUseTrialRole = response.RoleId;
				TrialRoleModel.Instance.SetCurUseTrialRole(response.RoleId, response.CurUseRoleInfo);
				callback?.Invoke(response.RoleId);
			}
		}
	}

	private void RegressActivityTrialRoleUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RegressActivityTrialRoleUpdateNotify val = (RegressActivityTrialRoleUpdateNotify)msg;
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
	}

	private void RegressTrialRoleUnlockNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (int item in ((RegressTrialRoleUnlockNotify)msg).RoleId)
		{
			UpdateActivatedTrialRoleInternal(item);
		}
	}

	private void UpdateActivatedTrialRoleInternal(int roleId, roleInfo? trialRoleInfo = null)
	{
		int? num = TrialRoleConfig.Instance?.GetTrialRoleGroupId(roleId);
		if (TrialRoleModel.Instance.GetDataByGroupId(num.Value).IsLocked())
		{
			ActivityRegressModel.Instance.ActivityData?.SetTrialRoleRedDotChecked(value: false);
		}
		TrialRoleModel.Instance.SetGroupTrialRoleId(roleId, trialRoleInfo);
	}

	public void RegressTrialRoleLvUpRequest(int trialRoleId)
	{
		RegressTrialRoleLvUpRequest val = RegressTrialRoleLvUpRequest.Create();
		val.TrialRoleId = trialRoleId;
		Net.Instance.Call((ERequestMessageId)15289, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			RegressTrialRoleLvUpResponse val2 = (RegressTrialRoleLvUpResponse)msg;
			if (val2 == null || (int)val2.Code != 0)
			{
				if (val2 != null)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, (EResponseMessageId)24032);
				}
			}
			else
			{
				UpdateActivatedTrialRoleInternal(val2.RoleId, val2.CurUseRoleInfo);
			}
		}), 0);
	}

	private void OnWorldDone()
	{
		ActivityStartConditionMap[ERecallStartCondition.WorldDone] = true;
		CheckIsStart();
	}

	private void OnActivityUpdate()
	{
		bool isActivityRecallReady = ActivityRegressModel.Instance.IsActivityRecallReady;
		ActivityStartConditionMap[ERecallStartCondition.RecallReady] = isActivityRecallReady;
		bool value = ActivityRegressModel.Instance.IsActivityRecallSplashFirstShow();
		ActivityStartConditionMap[ERecallStartCondition.FirstShow] = value;
		bool activityRecallForbidStart = ActivityRegressModel.Instance.ActivityRecallForbidStart;
		ActivityStartConditionMap[ERecallStartCondition.UnForbidStart] = !activityRecallForbidStart;
		bool isActivityOpen = ActivityRegressModel.Instance.IsActivityOpen;
		ActivityStartConditionMap[ERecallStartCondition.IsOpen] = isActivityOpen;
		CheckIsStart(isInstantly: true);
	}

	private void CheckIsStart(bool isInstantly = false)
	{
		bool flag = true;
		foreach (ERecallStartCondition value2 in Enum.GetValues(typeof(ERecallStartCondition)))
		{
			if (!ActivityStartConditionMap.TryGetValue(value2, out var value) || !value)
			{
				flag = false;
				value2.ToString();
				break;
			}
		}
		if (flag && !ActivityRegressModel.Instance.AlreadyStartView)
		{
			SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.Recall, ESplashScreenType.Config, () =>
			{
				UiManager.Instance.OpenView(EUiViewName.ActivityRegressStartupView);
			});
			SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask, isInstantly);
		}
	}

	private void OnInventoryUpdate(int configId, int count)
	{
		if (ActivityRegressModel.Instance.ActivityData != null && 20 == configId)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityRegressModel.Instance.ActivityId);
			ActivityRegressData activityData = ActivityRegressModel.Instance.ActivityData;
			int prevBpExp = activityData.PrevBpExp;
			IRegressLevelProgressData? levelProgressDataByScore = activityData.GetLevelProgressDataByScore(prevBpExp);
			IRegressLevelProgressData? levelProgressDataByScore2 = activityData.GetLevelProgressDataByScore(count);
			if (levelProgressDataByScore.HasValue && levelProgressDataByScore2.HasValue)
			{
				int level = levelProgressDataByScore.Value.Level;
				int level2 = levelProgressDataByScore2.Value.Level;
				float p = ((levelProgressDataByScore.Value.NeedScore > 0) ? ((float)levelProgressDataByScore.Value.CurScore / (float)levelProgressDataByScore.Value.NeedScore) : 0f);
				float p2 = ((levelProgressDataByScore2.Value.NeedScore > 0) ? ((float)levelProgressDataByScore2.Value.CurScore / (float)levelProgressDataByScore2.Value.NeedScore) : 0f);
				EventSystem.Instance.Emit(EEventName.RegressBpExpAnim, level, level2, p, p2);
				activityData.RefreshPrevBpExp();
			}
		}
	}

	public void OpenQuestionnaire(ERegressQuestionnaireType type)
	{
		Log.Instance.Info((ELogModule)245, (ELogAuthor)64, "回流活动->打开调查问卷", new ReadOnlySpan<(string, object)>(("type", (object)type)));
		bool flag = !KuroSdkController.Instance.CanUseSdk();
		string questionnaireUrl = GetQuestionnaireUrl(type);
		bool isLandscape = true;
		string title = "";
		if (flag)
		{
			MailModel.Instance.OpenWebBrowser(questionnaireUrl);
		}
		else
		{
			KuroSdkController.Instance.SdkOpenUrlWnd(title, questionnaireUrl, isLandscape, transparent: false);
		}
	}

	public void RequestQuestionOpen(ERegressQuestionnaireType type)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable regressQuestionnaireConfig = ActivityRegressConfig.Instance.GetRegressQuestionnaireConfig(type);
		RegressInvestigation questionConfig;
		if (regressQuestionnaireConfig.HasValue)
		{
			questionConfig = regressQuestionnaireConfig.Value;
			RegressQuestionOpenRequest val = RegressQuestionOpenRequest.Create();
			val.QuestionId = questionConfig.Id;
			Net.Instance.Call((ERequestMessageId)19262, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Expected Obj, but got Unknown
				Response((RegressQuestionOpenResponse)msg, status);
			}), 0);
		}
		void Response(RegressQuestionOpenResponse? response, CallbackStatus? _)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if (response != null)
			{
				if ((int)response.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, (EResponseMessageId)26352);
				}
				ActivityRegressModel.Instance.ActivityData.SetQuestionnaireReached(questionConfig.Id);
				EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityRegressModel.Instance.ActivityId);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CNewTrialRoleGetNightmarePhantomInstInfoRequest_003Ed__31))]
	public UniTask NewTrialRoleGetNightmarePhantomInstInfoRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CNewTrialRoleGetNightmarePhantomInstInfoRequest_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewTrialRoleGetNightmarePhantomInstInfoRequest_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public string GetQuestionnaireUrl(ERegressQuestionnaireType type)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		RegressInvestigation value = ActivityRegressConfig.Instance.GetRegressQuestionnaireConfig(type).Value;
		string value2 = LoginModel.Instance.GetServerId() ?? "";
		int? id = PlayerInfoModel.Instance.GetId();
		string stringConfig = ConfigCommonParamById.GetStringConfig("mail_question_key");
		int questionnaireId = value.QuestionnaireId;
		string hyperLink = value.HyperLink;
		string text = $"{questionnaireId}{id};{value2}{stringConfig}";
		text = UKuroStaticLibrary.HashStringWithSHA1(text);
		LanguageDefine value3 = LanguageConfig.Instance.GetLanguageDefineByLanguageCode(LanguageSystem.Instance.PackageLanguage).Value;
		int questionnaireId2 = value3.QuestionnaireId;
		return $"{hyperLink}?sojumpparm={id};{value2}&parmsign={text}&langv={questionnaireId2}";
	}

	public void RequestAllTaskScoreRewards()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RegressBonusReward> sortedRegressBonusRewardConfigList = ActivityRegressModel.Instance.ActivityData.GetSortedRegressBonusRewardConfigList();
		List<int> list = new List<int>();
		ActivityRegressModel.Instance.NeedShowExtraRewardView = false;
		for (int i = 0; i < sortedRegressBonusRewardConfigList.Count; i++)
		{
			RegressBonusReward config = sortedRegressBonusRewardConfigList[i];
			int id = config.Id;
			ERegressRewardState regressTaskScoreRewardState = ActivityRegressModel.Instance.ActivityData.GetRegressTaskScoreRewardState(config);
			ERegressRewardState regressTaskPayScoreRewardState = ActivityRegressModel.Instance.ActivityData.GetRegressTaskPayScoreRewardState(config);
			if ((i + 1) % 5 == 0 && regressTaskScoreRewardState == ERegressRewardState.Reached)
			{
				ActivityRegressModel.Instance.NeedShowExtraRewardView = true;
			}
			if (regressTaskScoreRewardState == ERegressRewardState.Reached || regressTaskPayScoreRewardState == ERegressRewardState.Reached)
			{
				list.Add(id);
			}
		}
		if (list.Count > 0)
		{
			RequestClaimScoreReward(list);
		}
	}

	public bool JumpByQuestConfig(RegressQuest config)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		ERegressTaskType taskType = (ERegressTaskType)config.TaskType;
		switch (taskType)
		{
		case ERegressTaskType.Constant:
		case ERegressTaskType.Once:
			switch ((ERegressConstantTaskSubType)config.TaskSubType)
			{
			case ERegressConstantTaskSubType.MainQuestAndRole:
			{
				int? firstUnFinishMainQuestId = ActivityRegressModel.Instance.GetFirstUnFinishMainQuestId();
				RoleQuest firstShowRoleQuest = ActivityRegressModel.Instance.GetFirstShowRoleQuest();
				if (firstUnFinishMainQuestId.HasValue)
				{
					return JumpToMainlineQuest(config);
				}
				if (firstShowRoleQuest != null)
				{
					return JumpToRoleQuest(config);
				}
				return JumpToMainlineQuest(config);
			}
			case ERegressConstantTaskSubType.Explore:
				return ExploreJump();
			default:
				SkipTaskManager.RunByConfigId(config.AccessPathId);
				return true;
			}
		case ERegressTaskType.Daily:
			AdventureGuideController.Instance.OpenGuideView(EUiTabViewName.DailyActivityTabView);
			return true;
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("taskType: ", taskType);
			buffer[1] = ("taskSubType: ", config.TaskSubType);
			buffer[2] = ("config: ", config);
			instance.Warn((ELogModule)245, (ELogAuthor)64, "回流活动->JumpToQuestView 没有定义该类型的回流活动任务跳转！", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		}
	}

	private bool JumpToMainlineQuest(RegressQuest config)
	{
		int? firstUnFinishMainQuestId = ActivityRegressModel.Instance.GetFirstUnFinishMainQuestId();
		if (!firstUnFinishMainQuestId.HasValue)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RecallActivity_Tips_01");
			return false;
		}
		UiManager.Instance.OpenView(EUiViewName.QuestView, firstUnFinishMainQuestId.Value);
		return true;
	}

	private bool JumpToRoleQuest(RegressQuest config)
	{
		RoleQuest firstShowRoleQuest = ActivityRegressModel.Instance.GetFirstShowRoleQuest();
		if (firstShowRoleQuest == null)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RecallActivity_Role_Precondition");
			return false;
		}
		UiManager.Instance.OpenView(EUiViewName.QuestView, firstShowRoleQuest.Id);
		return true;
	}

	public bool ExploreJump()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		ExploreAreaData firstUnlockArea = GetFirstUnlockArea();
		if (firstUnlockArea == null)
		{
			return false;
		}
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(firstUnlockArea.AreaId);
		if (!areaInfo.HasValue)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RecallActivity_Tips_01");
			return false;
		}
		Area value = areaInfo.Value;
		WorldMapViewOpenParams data = new WorldMapViewOpenParams
		{
			MarkId = value.DeliveryMarkId,
			MarkType = (EMarkType)value.DeliveryMarkType,
			StartScale = WorldMapModel.Instance.MapScaleMin,
			OpenFogId = 0
		};
		WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
		return true;
	}

	public ExploreAreaData? GetFirstUnlockArea()
	{
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, bool> allUnlockedAreas = MapModel.Instance.GetAllUnlockedAreas();
		if (allUnlockedAreas == null || allUnlockedAreas.Count <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RecallActivity_Tips_01");
			return null;
		}
		List<ExploreAreaData> list = new List<ExploreAreaData>();
		foreach (KeyValuePair<int, bool> item in allUnlockedAreas)
		{
			int key = item.Key;
			ExploreAreaData exploreAreaData = ExploreProgressModel.Instance.GetExploreAreaData(key);
			if (exploreAreaData != null)
			{
				list.Add(exploreAreaData);
			}
		}
		list.Sort((ExploreAreaData? a, ExploreAreaData? b) => a.GetProgress() - b.GetProgress());
		if (list.Count <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RecallActivity_Tips_01");
			Log.Instance.Warn((ELogModule)245, (ELogAuthor)64, "[回流活动]ActivityRegress->RecallDailyExploreTaskJump 探索任务跳转失败，当前没有探索度数据", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		foreach (ExploreAreaData item2 in list)
		{
			int areaId = item2.AreaId;
			Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
			if (!areaInfo.HasValue)
			{
				Log.Instance.Warn((ELogModule)245, (ELogAuthor)64, "[回流活动]ActivityRegress->RecallDailyExploreTaskJump 探索任务跳转缺少area配置, 请检查q.区域表", new ReadOnlySpan<(string, object)>(("areaId: ", (object)areaId)));
				continue;
			}
			Area value = areaInfo.Value;
			if (value.DeliveryMarkId == 0)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("RecallActivity_Tips_01");
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("areaId: ", areaId);
				buffer[1] = ("DeliveryMarkId: ", value.DeliveryMarkId);
				instance.Warn((ELogModule)245, (ELogAuthor)64, "[回流活动]ActivityRegress-> 探索任务跳转缺少DeliveryMarkId配置, 请检查q.区域表,并联系技术策划对齐", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			return item2;
		}
		return null;
	}

	public void RegressDisposableRewardRequest()
	{
		RegressDisposableRewardRequest val = RegressDisposableRewardRequest.Create();
		Net.Instance.Call((ERequestMessageId)27472, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			Response((RegressDisposableRewardResponse)msg, status);
		}), 0);
		static void Response(RegressDisposableRewardResponse? response, CallbackStatus? _)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if (response != null)
			{
				if ((int)response.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, (EResponseMessageId)20050);
				}
				else
				{
					ActivityRegressModel.Instance.ActivityData.DisposableReward = true;
					EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
				}
			}
		}
	}

	public bool IsNeedExtraRewardView()
	{
		return ActivityRegressModel.Instance.NeedShowExtraRewardView;
	}

	public RewardData<IBattlePassExtraRewardInfo> BuildExtraRewardData(List<RewardItemData> rewardItemDataList)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		List<RewardItemData> list = new List<RewardItemData>();
		ERegressGrade grade = ActivityRegressModel.Instance.Grade;
		IReadOnlyList<RegressBonusReward> readOnlyList = ActivityRegressConfig.Instance.GetRegressBonusRewardConfigList(grade) ?? Array.Empty<RegressBonusReward>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int regressTaskScore = ActivityRegressModel.Instance.ActivityData.GetRegressTaskScore();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			RegressBonusReward config = readOnlyList[i];
			if (regressTaskScore < config.NeedScore || ActivityRegressModel.Instance.ActivityData.GetRegressTaskPayScoreRewardState(config) == ERegressRewardState.Claim)
			{
				continue;
			}
			int payDrop = config.PayDrop;
			if (payDrop <= 0)
			{
				continue;
			}
			Nullable dropPackage = RewardConfig.Instance.GetDropPackage(payDrop);
			if (!dropPackage.HasValue)
			{
				continue;
			}
			DropPackage value = dropPackage.Value;
			foreach (KeyValuePair<int, int> item in value.DropPreview())
			{
				int key = item.Key;
				int value2 = item.Value;
				if (dictionary.ContainsKey(key))
				{
					dictionary[key] += value2;
				}
				else
				{
					dictionary[key] = value2;
				}
			}
		}
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int key2 = item2.Key;
			int value3 = item2.Value;
			list.Add(new RewardItemData(key2, value3));
		}
		list.Sort((RewardItemData a, RewardItemData b) =>
		{
			int qualityId = a.GetQualityId();
			int qualityId2 = b.GetQualityId();
			return (qualityId == qualityId2) ? (a.Count - b.Count) : (qualityId2 - qualityId);
		});
		return new RewardData<IBattlePassExtraRewardInfo>(new BattlePassExtraRewardInfo
		{
			Type = ERewardInfoType.BattlePassExtra,
			ViewName = EUiViewName.BattlePassExtraRewardView,
			CommonItems = rewardItemDataList,
			ExtraItems = list,
			TipsTextId = "Regress_BattlePass_Purchase_Tips",
			LeftAction = () =>
			{
				UiManager.Instance.OpenView(EUiViewName.RegressBpPayView);
			},
			RightAction = () =>
			{
			}
		});
	}

	public void RequestBuyBattlePassLevel(int level)
	{
		RegressBuyBonusLvRequest val = RegressBuyBonusLvRequest.Create();
		val.BuyLv = level;
		Net.Instance.Call((ERequestMessageId)18085, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? _, CallbackStatus? __) =>
		{
			EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
		}), 0);
	}

	private void OnPayItemSuccess(PayItemSuccess notify)
	{
		if (notify.PayItemId == 46)
		{
			ActivityRegressModel.Instance.ActivityData.SetPayRewardUnlock(value: true);
			EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
			UiManager.Instance.OpenView(EUiViewName.RegressBpLevelUpTipsView);
		}
	}

	public static void OpenGameIntroductionByRoleId(int roleId)
	{
		string text = ChannelModel.Instance.GameIntroductionUrl;
		if (text == "")
		{
			text = ((!KuroSdkController.Instance.GetIfGlobalSdk()) ? CommonConfig.Instance.GetGameIntroductionUrl() : CommonConfig.Instance.GetGameIntroductionGlobalUrl());
		}
		string url = PublicUtil.Instance.GetExternalUrl(text, PublicUtil.EExternalUrlReason.GameIntroduction) + $"&role_id={roleId}";
		GameInformationClickLogEvent logData = new GameInformationClickLogEvent();
		LogReportController.Instance.LogReport(logData);
		KuroSdkController.Instance.OpenWebView("", url, isLandscape: true, WebViewOpenSource.GameIntroduction);
	}

	public void OpenTrialRoleView(int? selectedGroupId = null)
	{
		NewPlayerSupportTrialRoleViewModel newPlayerSupportTrialRoleViewModel = new NewPlayerSupportTrialRoleViewModel(ETrialRoleType.ReturnSupportTrial, ConfigCommonParamById.GetStringConfig("NewPlayerSupportTrialRoleIcon"), ConfigCommonParamById.GetStringConfig("NewPlayerSupportTrialRoleTitle"), 465, selectedGroupId);
		newPlayerSupportTrialRoleViewModel.SetRequestTrialRoleLvUpFunc(RegressTrialRoleLvUpRequest);
		newPlayerSupportTrialRoleViewModel.SetRequestSetCurUseTrialRoleFunc(RegressSetCurUseTrialRoleRequest);
		Dictionary<int, string> trialRoleUnlockDesc = ActivityRegressConfig.Instance.GetTrialRoleUnlockDesc(ActivityRegressModel.Instance.ActivityId);
		newPlayerSupportTrialRoleViewModel.SetTrialRoleGroupUnlockDesc(trialRoleUnlockDesc);
		UiManager.Instance.OpenView(EUiViewName.ActivityNewPlayerSupportTrialRoleView, newPlayerSupportTrialRoleViewModel);
	}

	public static void RegressStartJumpToActivity(Action callback)
	{
		bool flag = UiManager.Instance.IsViewOpen(EUiViewName.ActivityRegressNewVersionMainView);
		UiManager.Instance.CloseView(flag ? EUiViewName.ActivityRegressNewVersionMainView : EUiViewName.ActivityRegressMainView, (bool _) =>
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.AdventureGuideView))
			{
				UiManager.Instance.CloseView(EUiViewName.AdventureGuideView);
			}
			callback();
		});
	}

	public static ActivityRegressController GetOrCreateInstance()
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
		_Instance = new ActivityRegressController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRegressController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
