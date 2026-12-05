using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

[Controller(0)]
public class MultiMotorController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName viewName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				if (viewName == EUiViewName.MultiMotorChoseLevelView)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.MultiMotorChoseLevelView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnOpenSubView_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0085;
				}
				result = false;
				goto end_IL_0007;
				IL_0085:
				result = val.GetResult().HasValue;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private bool IsPendingWorldDoneHandle;

	private bool HasPendingStartNotify;

	private static MultiMotorController? _Instance;

	public static MultiMotorController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)28720, (Action<IMessage, CallbackStatus>)OnlineMotorSettleNotify);
		Net.Instance.Register((ENotifyMessageId)21549, (Action<IMessage, CallbackStatus>)MotorOnlineRankSnapshotNotify);
		Net.Instance.Register((ENotifyMessageId)20286, (Action<IMessage, CallbackStatus>)OnlineMotorUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20033, (Action<IMessage, CallbackStatus>)OnlineMotorStartNotify);
		Net.Instance.Register((ENotifyMessageId)28235, (Action<IMessage, CallbackStatus>)OnlineMotorEndNotify);
		Net.Instance.Register((ENotifyMessageId)29052, (Action<IMessage, CallbackStatus>)MotorOnlineRankRuleIdsNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28720);
		Net.Instance.UnRegister((ENotifyMessageId)21549);
		Net.Instance.UnRegister((ENotifyMessageId)20286);
		Net.Instance.UnRegister((ENotifyMessageId)20033);
		Net.Instance.UnRegister((ENotifyMessageId)28235);
		Net.Instance.UnRegister((ENotifyMessageId)29052);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
	}

	public void OnMultiMotorDataInit()
	{
		if (IsPendingWorldDoneHandle)
		{
			IsPendingWorldDoneHandle = false;
			OnWorldDone();
		}
	}

	public void OnMultiMotorMainViewOpened()
	{
		if (HasPendingStartNotify)
		{
			HasPendingStartNotify = false;
			EventSystem.Instance.Emit(EEventName.MultiMotorStart);
		}
	}

	private void OnWorldDone()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (CheckInMultiMotorParkourDungeon() && !UiManager.Instance.IsViewOpen(EUiViewName.MultiMotorMainView))
		{
			int instanceId = CreatureModel.Instance.GetInstanceId();
			Nullable motorMultiParkourLevelByInstId = MultiMotorConfig.Instance.GetMotorMultiParkourLevelByInstId(instanceId);
			OnlineMotorLevel value = motorMultiParkourLevelByInstId.Value;
			MultiMotorData activityDataById = GetActivityDataById(value.ActivityId);
			if (activityDataById == null)
			{
				IsPendingWorldDoneHandle = true;
				return;
			}
			activityDataById.InitLevelRankData();
			Dictionary<int, MultiMotorLevelData> levelDataMap = activityDataById.LevelDataMap;
			value = motorMultiParkourLevelByInstId.Value;
			levelDataMap.TryGetValue(value.Id, out MultiMotorLevelData value2);
			UiManager.Instance.OpenView(EUiViewName.MultiMotorMainView, value2);
		}
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__9))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckInMultiMotorParkourDungeon()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			int instanceId = CreatureModel.Instance.GetInstanceId();
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
			if (!config.HasValue)
			{
				return false;
			}
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.InstSubType == 57;
		}
		return false;
	}

	private MultiMotorData GetActivityDataById(int activityId)
	{
		return ActivityModel.Instance.GetActivityById(activityId) as MultiMotorData;
	}

	private void OnlineMotorSettleNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<OnlineMotorSettleInfo> settleInfos = ((OnlineMotorSettleNotify)msg).SettleInfos;
		UiManager.Instance.OpenView(EUiViewName.MultiMotorSettlementView, settleInfos);
		if (UiManager.Instance.IsViewShow(EUiViewName.MultiMotorMainView))
		{
			UiManager.Instance.CloseView(EUiViewName.MultiMotorMainView);
		}
	}

	private void MotorOnlineRankSnapshotNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		MotorOnlineRankSnapshotNotify val = (MotorOnlineRankSnapshotNotify)msg;
		MultiMotorData activityData = MultiMotorModel.Instance.ActivityData;
		foreach (MotorOnlineRankPlayerInfo motorOnlinePlayerInfo in val.MotorOnlinePlayerInfoList)
		{
			if (activityData != null)
			{
				activityData.LevelBattleRankMap[motorOnlinePlayerInfo.PlayerId] = motorOnlinePlayerInfo.Rank;
			}
		}
		EventSystem.Instance.Emit(EEventName.MultiMotorRankInfoRefresh);
	}

	public void MotorOnlineProgressReportPush(int instId, float progress)
	{
		MotorOnlineProgressReportPush val = MotorOnlineProgressReportPush.Create();
		val.InstId = instId;
		val.Progress = (int)progress;
		Net.Instance.Send((EPushMessageId)18346, (IMessage)(object)val);
	}

	public void MotorOnlineRewardRequest(int levelId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		bool isGlobalTask = levelId < 0;
		MultiMotorData? multiMotorData;
		if (!isGlobalTask)
		{
			OnlineMotorLevel value = MultiMotorConfig.Instance.GetMotorMultiParkourLevelById(levelId).Value;
			multiMotorData = GetActivityDataById(value.ActivityId);
		}
		else
		{
			multiMotorData = MultiMotorModel.Instance.ActivityData;
		}
		MultiMotorData activityData = multiMotorData;
		if (activityData == null)
		{
			Log.Instance.Error((ELogModule)313, (ELogAuthor)5, "联机摩托跑酷活动数据不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		OnlineMotorActivityLevelRequest val = OnlineMotorActivityLevelRequest.Create();
		List<int> taskList = new List<int>();
		foreach (KeyValuePair<int, MultiMotorTaskData> item in activityData.TaskDataMap)
		{
			MultiMotorTaskData value2 = item.Value;
			if (isGlobalTask && value2.IsGlobalTask && value2.IsFinished)
			{
				taskList.Add(-item.Key);
			}
			else if (!isGlobalTask && !value2.IsGlobalTask && value2.LevelId == levelId && value2.IsFinished)
			{
				taskList.Add(item.Key);
			}
		}
		val.RewardIds.AddRange((IEnumerable<int>)taskList);
		val.RewardType = (OnlineMotorRewardType)(isGlobalTask ? 1 : 0);
		Net.Instance.Call((ERequestMessageId)24796, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			OnlineMotorActivityLevelResponse val2 = (OnlineMotorActivityLevelResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18856);
				}
				else
				{
					foreach (int item2 in taskList)
					{
						int key = (isGlobalTask ? (-item2) : item2);
						if (activityData.TaskDataMap.TryGetValue(key, out MultiMotorTaskData value3))
						{
							value3.RefreshState(EActivityTaskState.FinishedAndClaimed);
						}
					}
					EventSystem.Instance.Emit(EEventName.MultiMotorRefresh);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityData.Id);
				}
			}
		}), 0);
	}

	private void OnlineMotorUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		OnlineMotorUpdateNotify val = (OnlineMotorUpdateNotify)msg;
		MultiMotorData multiMotorData = MultiMotorModel.Instance?.ActivityData;
		if (multiMotorData == null)
		{
			Log.Instance.Error((ELogModule)313, (ELogAuthor)5, "联机摩托跑酷活动数据不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (val.LevelInfo != null)
		{
			OnlineMotorLevelInfo levelInfo = val.LevelInfo;
			if (!multiMotorData.LevelDataMap.TryGetValue(levelInfo.LevelId, out MultiMotorLevelData value))
			{
				MultiMotorLevelData multiMotorLevelData = new MultiMotorLevelData(levelInfo.LevelId);
				multiMotorLevelData.RefreshByLevelInfo(levelInfo);
				multiMotorData.LevelDataMap[levelInfo.LevelId] = multiMotorLevelData;
			}
			else
			{
				value.RefreshByLevelInfo(levelInfo);
			}
		}
		if (val.ActivityTasks != null)
		{
			foreach (OnlineMotorTask globalTask in val.ActivityTasks.GlobalTasks)
			{
				if (!multiMotorData.TaskDataMap.TryGetValue(-globalTask.TaskId, out MultiMotorTaskData value2))
				{
					MultiMotorTaskData multiMotorTaskData = new MultiMotorTaskData(-globalTask.TaskId);
					multiMotorTaskData.LevelId = -1;
					multiMotorData.TaskDataMap[-globalTask.TaskId] = multiMotorTaskData;
				}
				else
				{
					value2.RefreshByTaskInfo(globalTask);
				}
			}
			foreach (OnlineMotorTask levelTask in val.ActivityTasks.LevelTasks)
			{
				if (!multiMotorData.TaskDataMap.TryGetValue(levelTask.TaskId, out MultiMotorTaskData value3))
				{
					MultiMotorTaskData multiMotorTaskData2 = new MultiMotorTaskData(levelTask.TaskId);
					Nullable motorLevelTaskByTaskId = MultiMotorConfig.Instance.GetMotorLevelTaskByTaskId(levelTask.TaskId);
					int levelId;
					if (!motorLevelTaskByTaskId.HasValue)
					{
						levelId = 0;
					}
					else
					{
						OnlineMotorLevelTask valueOrDefault = motorLevelTaskByTaskId.GetValueOrDefault();
						levelId = valueOrDefault.LevelId;
					}
					multiMotorTaskData2.LevelId = levelId;
					multiMotorData.TaskDataMap[levelTask.TaskId] = multiMotorTaskData2;
				}
				else
				{
					value3.RefreshByTaskInfo(levelTask);
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, multiMotorData.Id);
	}

	private void OnlineMotorStartNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		OnlineMotorStartNotify val = (OnlineMotorStartNotify)msg;
		MultiMotorModel.Instance.StartFlowTime = MathUtils.Instance.LongToBigInt(val.BeginTime);
		if (!UiManager.Instance.IsViewOpen(EUiViewName.MultiMotorMainView))
		{
			HasPendingStartNotify = true;
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.MultiMotorStart);
		}
	}

	private void OnlineMotorEndNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		OnlineMotorEndNotify val = (OnlineMotorEndNotify)msg;
		EventSystem.Instance.Emit(EEventName.MultiMotorPassLine, val.PlayerId);
	}

	private void MotorOnlineRankRuleIdsNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (MotorOnlineParkPlayerRuleInfo motorOnlinePlayerInfo in ((MotorOnlineRankRuleIdsNotify)msg).MotorOnlinePlayerInfoList)
		{
			foreach (int ruleId in motorOnlinePlayerInfo.RuleIds)
			{
				EventSystem.Instance.Emit(EEventName.MultiMotorBuffRefresh, motorOnlinePlayerInfo.PlayerId, ruleId);
			}
		}
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiView_ActivityMotorRace";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new MultiMotorSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		MultiMotorModel.Instance.ActivityId = data.Id;
		return new MultiMotorData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public static MultiMotorController GetOrCreateInstance()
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
		_Instance = new MultiMotorController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MultiMotorController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
