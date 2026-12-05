using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Interaction;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class FightPhotoController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterFightPhotoDungeonDirectly_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotoController _003C_003E4__this;

		public int activityId;

		public int levelId;

		public int instanceId;

		public int[] roleIds;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoController fightPhotoController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				if (num != 0)
				{
					fightPhotoController.LeaveInstanceDungeon(needRequestLeave: false);
					PhotoFightCtx val = PhotoFightCtx.Create();
					val.ActivityId = activityId;
					val.LevelId = levelId;
					InstanceDungeonModel.Instance.InstanceEnterContentText.PhotoFightCtx = val;
					val2 = InstanceDungeonController.Instance.PrewarTeamFightRequest(instanceId, new List<int>(roleIds)).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterFightPhotoDungeonDirectly_003Ed__22>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val2.GetResult())
				{
					fightPhotoController.GetActivityData().SetCurrentLevelId(levelId);
				}
				else
				{
					LoadingModel.Instance.ClearSpecifiedLoadingConfig();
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
	private struct _003COnOpenSubView_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FightPhotoController _003C_003E4__this;

		public EUiViewName viewName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoController fightPhotoController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				}
				FightPhotoActivityData activityData = fightPhotoController.GetActivityData();
				if (activityData == null)
				{
					result = false;
				}
				else
				{
					if (viewName == EUiViewName.FightPhotoMainView)
					{
						val = UiManager.Instance.OpenViewAsync(EUiViewName.FightPhotoMainView, activityData).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnOpenSubView_003Ed__18>(ref val, ref this);
							return;
						}
						goto IL_00a0;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00a0:
				result = val.GetResult().HasValue;
				end_IL_000e:;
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

	public readonly string[] StepTextIdList = new string[3] { "PhotographicTipMainText_01", "PhotographicTipMainText_02", "PhotographicTipMainText_03" };

	private const int MAX_STEP_NUM = 3;

	private FightPhotoActivityData? FightPhotoActivityData;

	private int StepCount;

	private long EnterDungeonTimestampMs;

	private long ColorAdjustDurationMs;

	private BP_CameraShot_C? CameraShotActor;

	private static FightPhotoController? _Instance;

	public static FightPhotoController Instance => _Instance;

	public BP_CameraShot_C? GetCameraShotActor()
	{
		return CameraShotActor;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)17633, (Action<IMessage, CallbackStatus>)OnTaskInfoUpdate);
		Net.Instance.Register((ENotifyMessageId)18787, (Action<IMessage, CallbackStatus>)OnLevelInfoUpdate);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17633);
		Net.Instance.UnRegister((ENotifyMessageId)18787);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Remove(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
		throw new Exception("Method not implemented.");
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityBattlePhoto";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new FightPhotoActivitySubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return FightPhotoActivityData = new FightPhotoActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		EUiViewName[] array = new EUiViewName[2]
		{
			EUiViewName.FightPhotoMainView,
			EUiViewName.FightPhotoRewardView
		};
		foreach (EUiViewName viewName in array)
		{
			if (UiManager.Instance.IsViewOpen(viewName))
			{
				return true;
			}
		}
		return false;
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.FightPhotoUnlockTipView);
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__18))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public FightPhotoActivityData? GetActivityData()
	{
		if (FightPhotoActivityData == null)
		{
			Log.Instance.Error((ELogModule)291, (ELogAuthor)72, "战斗拍照活动数据为空", default(ReadOnlySpan<(string, object)>));
		}
		return FightPhotoActivityData;
	}

	private void OnTaskInfoUpdate(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhotoFightResultNotify val = (PhotoFightResultNotify)msg;
		FightPhotoActivityData.UpdateTaskData((IReadOnlyList<PhotoFightTargetPb>)val.Targets);
	}

	private void OnLevelInfoUpdate(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhotoFightLevelInfoNotify val = (PhotoFightLevelInfoNotify)msg;
		FightPhotoActivityData.UpdateLevelData((IReadOnlyList<PhotoFightLevelPb>)val.PhotoFightLevelInfos, isInit: false);
	}

	[AsyncStateMachine(typeof(_003CEnterFightPhotoDungeonDirectly_003Ed__22))]
	public UniTask EnterFightPhotoDungeonDirectly(int activityId, int levelId, int instanceId, int[] roleIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterFightPhotoDungeonDirectly_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.activityId = activityId;
		obj.levelId = levelId;
		obj.instanceId = instanceId;
		obj.roleIds = roleIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterFightPhotoDungeonDirectly_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestTaskReward(int[] taskIds)
	{
		FightPhotoActivityData activityData = GetActivityData();
		PhotoFightTaskRewardRequest val = PhotoFightTaskRewardRequest.Create();
		val.TargetIds.AddRange((IEnumerable<int>)taskIds);
		val.ActivityId = activityData.Id;
		Net.Instance.Call((ERequestMessageId)24443, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PhotoFightTaskRewardResponse val2 = (PhotoFightTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20913);
				}
				else
				{
					activityData.UpdateTaskRewardStatus((IReadOnlyList<PhotoFightTargetPb>)val2.Targets);
				}
			}
		}), 0);
	}

	public void RequestInstanceSettle()
	{
		PhotoFightSettleRequest val = PhotoFightSettleRequest.Create();
		Net.Instance.Call((ERequestMessageId)15995, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PhotoFightSettleResponse val2 = (PhotoFightSettleResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26567);
			}
		}), 0);
	}

	public bool CheckInFightPhotoDungeon()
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
			return valueOrDefault.InstSubType == 42;
		}
		return false;
	}

	private void OnActiveBattleView()
	{
		if (FightPhotoActivityData != null && CheckInFightPhotoDungeon())
		{
			UiManager.Instance.OpenView(EUiViewName.FightPhotoFocusView);
			int currentStepCount = GetCurrentStepCount();
			if (currentStepCount < 3 && StepCount < currentStepCount)
			{
				StepCount = currentStepCount;
				ShowFightPhotoTips(StepTextIdList[currentStepCount]);
			}
		}
	}

	public void LeaveInstanceDungeon(bool needRequestLeave = true)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckInFightPhotoDungeon())
		{
			return;
		}
		if (EnterDungeonTimestampMs > 0)
		{
			ReportFightPhotoDuration();
			EnterDungeonTimestampMs = 0L;
		}
		PhotographModel.Instance.SetPhotographTimeDilation(1f);
		AudioSystem.Instance.SetState("game_sys_fightphoto", "none", true);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.ForceNoPerBoneMotionBlur 0", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "fx.Niagara.FixScaleZeroProblem 0", (APlayerController)null);
		PhotographController.Instance.ClearAllSavedFightPhotos();
		if (CameraShotActor != null)
		{
			ActorSystem.Instance.Put("FightPhotoController.LeaveInstanceDungeon", (AActor)(object)CameraShotActor, (TClearFunction)null);
			CameraShotActor = null;
		}
		if (needRequestLeave)
		{
			if (FightPhotoActivityData != null && !FightPhotoActivityData.CheckIfClose())
			{
				FightPhotoActivityData.IsNeedShowFightPhotoMainView = true;
			}
			InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0);
		}
		StepCount = 0;
	}

	public void AddColorAdjustDuration(long time)
	{
		if (time > 0)
		{
			ColorAdjustDurationMs += time;
		}
	}

	private void ReportFightPhotoDuration()
	{
		FightPhotoLevelData fightPhotoLevelData = GetActivityData()?.GetCurrentLevelData();
		if (fightPhotoLevelData == null)
		{
			return;
		}
		FightPhotoDurationLogEvent fightPhotoDurationLogEvent = new FightPhotoDurationLogEvent();
		fightPhotoDurationLogEvent.i_total_duration = (int)Math.Floor((double)(DateTimeOffset.Now.ToUnixTimeMilliseconds() - EnterDungeonTimestampMs) / 1000.0);
		fightPhotoDurationLogEvent.i_add_time = (int)Math.Floor((double)ColorAdjustDurationMs / 1000.0);
		List<int> roleIdList = fightPhotoLevelData.GetRoleIdList();
		fightPhotoDurationLogEvent.o_team_character = new List<int>(roleIdList);
		Span<int> trialRoleList = fightPhotoLevelData.TrialRoleList;
		List<FightPhotoTeamSkinData> list = new List<FightPhotoTeamSkinData>();
		foreach (int item in roleIdList)
		{
			FightPhotoTeamSkinData fightPhotoTeamSkinData = new FightPhotoTeamSkinData();
			fightPhotoTeamSkinData.skin_id = RoleSkinModel.Instance.GetRoleSkinIdByRoleId(item);
			fightPhotoTeamSkinData.is_trial = (trialRoleList.Contains(item) ? 1 : 0);
			list.Add(fightPhotoTeamSkinData);
		}
		fightPhotoDurationLogEvent.o_team_suit = list;
		fightPhotoDurationLogEvent.i_result = PhotographController.Instance.GetSavedFightPhotos().Count;
		fightPhotoDurationLogEvent.i_inst_id = fightPhotoLevelData.InstanceId;
		fightPhotoDurationLogEvent.i_inst_diff = (fightPhotoLevelData.IsDifficulty ? 1 : 0);
		fightPhotoDurationLogEvent.s_trace_id = CreatureModel.Instance.GetSceneTraceId().ToString();
		LogReportController.Instance.LogReport(fightPhotoDurationLogEvent);
	}

	private void OnWorldDone()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (FightPhotoActivityData != null && FightPhotoActivityData.IsNeedShowFightPhotoMainView)
		{
			AddMainViewSplashTask();
		}
		if (CheckInFightPhotoDungeon())
		{
			EnterDungeonTimestampMs = DateTimeOffset.Now.ToUnixTimeMilliseconds();
			ColorAdjustDurationMs = 0L;
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.ForceNoPerBoneMotionBlur 1", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "fx.Niagara.FixScaleZeroProblem 1", (APlayerController)null);
			FightPhotoModel.Instance.InitDefaultSetupOption();
			if (CameraShotActor != null)
			{
				ActorSystem.Instance.Put("FightPhotoController.OnWorldDone", (AActor)(object)CameraShotActor, (TClearFunction)null);
				CameraShotActor = null;
			}
			CameraShotActor = ActorSystem.Instance.Get(BP_CameraShot_C.StaticClass(), new FTransformDouble(), (AActor)null, true) as BP_CameraShot_C;
		}
	}

	private void AddMainViewSplashTask()
	{
		SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.None, ESplashScreenType.Other, () =>
		{
			UiManager.Instance.OpenView(EUiViewName.FightPhotoMainView, FightPhotoActivityData);
		});
		SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask);
	}

	private int GetCurrentStepCount()
	{
		return PhotographController.Instance.GetSavedFightPhotos().Count;
	}

	public void ShowFightPhotoTips(string textId)
	{
		if (Array.IndexOf(StepTextIdList, textId) < 0 || UiManager.Instance.IsViewShow(EUiViewName.BattleView))
		{
			TableTextArgNew mainTextObj = new TableTextArgNew(textId);
			GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.FightPhotoEventTip, mainTextObj);
		}
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		if (FightPhotoActivityData != null && closeActivities.Contains(FightPhotoActivityData.Id) && CheckInFightPhotoDungeon())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FightPhotoActivityEnd);
			confirmBoxDataNew.FunctionMap[1] = confirmCallback;
			confirmBoxDataNew.FunctionMap[0] = confirmCallback;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		void confirmCallback()
		{
			LeaveInstanceDungeon();
		}
	}

	public static FightPhotoController GetOrCreateInstance()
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
		_Instance = new FightPhotoController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FightPhotoController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
