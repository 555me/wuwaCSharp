using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.BattleUi.BattleViewDynamicUI;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync;

[Controller(0)]
public class ActivityMechaSyncController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityMechaSyncController _003C_003E4__this;

		public EUiViewName viewName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityMechaSyncController activityMechaSyncController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				}
				if (activityMechaSyncController.ActivityData == null)
				{
					Log.Instance.Error((ELogModule)359, (ELogAuthor)107, "[OnOpenSubView] : 机甲同步活动数据不存在，无法打开活动界面", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					if (viewName == EUiViewName.ActivityMechaSyncMainView)
					{
						val = UiManager.Instance.OpenViewAsync(viewName, activityMechaSyncController.ActivityData).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnOpenSubView_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_00c9;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00c9:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestEnterLevelAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int levelId;

		public int mainRoleId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ef;
				}
				Nullable mechaSyncLevels = MechaSyncConfig.Instance.GetMechaSyncLevels(levelId);
				if (mechaSyncLevels.HasValue)
				{
					MechaSyncCtx val2 = MechaSyncCtx.Create();
					val2.LevelId = levelId;
					val2.SkillBranchId.Add(RoleModel.Instance.GetRoleCurrentBranchId(mainRoleId));
					InstanceDungeonModel.Instance.InstanceEnterContentText.MechaSyncCtx = val2;
					InstanceDungeonController instance = InstanceDungeonController.Instance;
					MechaSyncLevels value = mechaSyncLevels.Value;
					val = instance.PrewarTeamFightRequest(value.InstId, new List<int>(1) { mainRoleId }).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestEnterLevelAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_00ef;
				}
				result = false;
				goto end_IL_0007;
				IL_00ef:
				result = val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunDungeonRequestAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityMechaSyncController _003C_003E4__this;

		public Func<UniTask<bool>> request;

		private Awaiter<bool> _003C_003Eu__1;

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
			ActivityMechaSyncController activityMechaSyncController = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0028;
				}
				if (!activityMechaSyncController.IsDungeonRequesting)
				{
					activityMechaSyncController.IsDungeonRequesting = true;
					goto IL_0028;
				}
				result = false;
				goto end_IL_000e;
				IL_0028:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = request().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRunDungeonRequestAsync_003Ed__25>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result = val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						activityMechaSyncController.IsDungeonRequesting = false;
					}
				}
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

	private int ActivityId;

	private ActivityMechaSyncData? ActivityData;

	private BaseBehaviorTree? WaveTree;

	private bool NeedOpenLevelViewAfterLeave;

	private MechaSyncPendingSettleContext PendingSettleContext;

	private bool IsDungeonRequesting;

	private static ActivityMechaSyncController? _Instance;

	public int MyActivityId => ActivityId;

	public ActivityMechaSyncData? MyActivityData => ActivityData;

	public static ActivityMechaSyncController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnInstanceChange, OnInstanceChange);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.LeaveInstanceDungeonConfirm, (Action)OnLeaveInstanceDungeonConfirm);
		EventSystem.Instance.Add(EEventName.GeneralLogicTreeWakeUp, (Action)TryInitSpecialWaveTips);
		EventSystem.Instance.Add(EEventName.OnLinkExplosionEndAddBuff, (Action)OnLinkExplosionEndAddBuff);
		EventSystem.Instance.Add(EEventName.OnLinkExplosionEndClearBuff, (Action)OnLinkExplosionEndClearBuff);
		TryInitSpecialWaveTips();
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.OnInstanceChange, OnInstanceChange);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.LeaveInstanceDungeonConfirm, (Action)OnLeaveInstanceDungeonConfirm);
		EventSystem.Instance.Remove(EEventName.GeneralLogicTreeWakeUp, (Action)TryInitSpecialWaveTips);
		EventSystem.Instance.Remove(EEventName.OnLinkExplosionEndAddBuff, (Action)OnLinkExplosionEndAddBuff);
		EventSystem.Instance.Remove(EEventName.OnLinkExplosionEndClearBuff, (Action)OnLinkExplosionEndClearBuff);
		ClearSpecialWaveTips();
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityMechaSyncMainView, data);
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__14))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_MechaSyncMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityMechaSyncSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		ActivityData = new ActivityMechaSyncData();
		return ActivityData;
	}

	public bool IsInMechaSyncDungeon()
	{
		int instanceId = CreatureModel.Instance.GetInstanceId();
		return MechaSyncConfig.Instance.GetMechaSyncLevelsByInstId(instanceId).HasValue;
	}

	private void OnLeaveInstanceDungeonConfirm()
	{
		if (IsInMechaSyncDungeon())
		{
			RequestSettle(EMechaSyncSettleReason.ManualExit);
		}
	}

	public void LeaveInstanceDungeon()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(RunDungeonRequestAsync(() =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0);
		}));
	}

	public UniTask<bool> ReChallengeInstanceDungeon()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		return RunDungeonRequestAsync(() =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return InstanceDungeonEntranceController.Instance.RestartInstanceDungeon(rechallengeInInst: true);
		});
	}

	public UniTask<bool> EnterLevelAsync(int levelId, int mainRoleId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return RunDungeonRequestAsync(() =>
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			return RequestEnterLevelAsync(levelId, mainRoleId);
		});
	}

	[AsyncStateMachine(typeof(_003CRequestEnterLevelAsync_003Ed__24))]
	private UniTask<bool> RequestEnterLevelAsync(int levelId, int mainRoleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestEnterLevelAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.levelId = levelId;
		obj.mainRoleId = mainRoleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestEnterLevelAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunDungeonRequestAsync_003Ed__25))]
	private UniTask<bool> RunDungeonRequestAsync(Func<UniTask<bool>> request)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRunDungeonRequestAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.request = request;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunDungeonRequestAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnInstanceChange(int oldInstanceId, int newInstanceId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		bool hasValue = MechaSyncConfig.Instance.GetMechaSyncLevelsByInstId(oldInstanceId).HasValue;
		Nullable mechaSyncLevelsByInstId = MechaSyncConfig.Instance.GetMechaSyncLevelsByInstId(newInstanceId);
		if (hasValue && !mechaSyncLevelsByInstId.HasValue)
		{
			NeedOpenLevelViewAfterLeave = true;
		}
		if (mechaSyncLevelsByInstId.HasValue)
		{
			ActivityMechaSyncData? activityData = ActivityData;
			if (activityData != null)
			{
				MechaSyncLevels value = mechaSyncLevelsByInstId.Value;
				activityData.SetNewLevelEnterState(value.Id, isRead: true);
			}
		}
		ClearSpecialWaveTips();
	}

	private void OnWorldDone()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (IsInMechaSyncDungeon())
		{
			NeedOpenLevelViewAfterLeave = false;
			if (BattleLinkModel.Instance.CheckInNewBattleLink())
			{
				UniTaskExtensions.Forget<bool>(BattleLinkModel.Instance.PreloadTeamRoleRes().Promise);
			}
			BattleViewDynamicUIController.Instance.TryCreateDynamicUI(EBattleViewDynamicUIType.MechaSyncLink);
		}
		else
		{
			TryOpenLevelViewAfterLeaveDungeon();
		}
	}

	private void TryOpenLevelViewAfterLeaveDungeon()
	{
		bool needOpenLevelViewAfterLeave = NeedOpenLevelViewAfterLeave;
		NeedOpenLevelViewAfterLeave = false;
		if (needOpenLevelViewAfterLeave && ActivityData != null)
		{
			SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.None, ESplashScreenType.Other, () =>
			{
				UiManager.Instance.OpenView(EUiViewName.ActivityMechaSyncMainView, ActivityData);
			});
			SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask);
		}
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)17242, (Action<IMessage, CallbackStatus>)OnTaskInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)29076, (Action<IMessage, CallbackStatus>)OnLevelInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)23807, (Action<IMessage, CallbackStatus>)OnSettleNotify);
		Net.Instance.Register((ENotifyMessageId)28438, (Action<IMessage, CallbackStatus>)OnNewLinkScoreWindowNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17242);
		Net.Instance.UnRegister((ENotifyMessageId)29076);
		Net.Instance.UnRegister((ENotifyMessageId)23807);
		Net.Instance.UnRegister((ENotifyMessageId)28438);
	}

	private void OnTaskInfoUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MechaSyncTaskInfoUpdateNotify val = (MechaSyncTaskInfoUpdateNotify)msg;
		if (val != null)
		{
			ActivityData?.OnTaskInfoUpdateNotify(val);
		}
	}

	private void OnLevelInfoUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MechaSyncLevelInfoUpdateNotify val = (MechaSyncLevelInfoUpdateNotify)msg;
		if (val != null)
		{
			ActivityData?.OnLevelInfoUpdateNotify(val);
		}
	}

	private void OnSettleNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MechaSyncSettleNotify val = (MechaSyncSettleNotify)msg;
		if (val != null)
		{
			ActivityData?.OnSettleNotify(val);
			EMechaSyncSettleReason settleReason = PendingSettleContext.Finish();
			if (val.IsSuccess)
			{
				MechaSyncResultViewData param = MechaSyncResultViewData.Build(val, settleReason);
				UiManager.Instance.OpenView(EUiViewName.ActivityMechaSyncResultView, param);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.ActivityMechaSyncFailResultView);
			}
		}
	}

	public void RequestSettle(EMechaSyncSettleReason reason = EMechaSyncSettleReason.Normal)
	{
		if (!PendingSettleContext.TryStart(reason))
		{
			return;
		}
		MechaSyncSettleRequest val = MechaSyncSettleRequest.Create();
		Action<IMessage, CallbackStatus> action = (IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			MechaSyncSettleResponse val2 = (MechaSyncSettleResponse)msg;
			if (val2 == null)
			{
				PendingSettleContext.Clear();
			}
			else if ((int)val2.ErrorCode != 0)
			{
				PendingSettleContext.Clear();
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21333);
			}
		};
		Net.Instance.Call((ERequestMessageId)21335, (IMessage)(object)val, action, 0);
	}

	public void RequestBatchReward(int activityId, List<int> taskIds)
	{
		if (taskIds.Count == 0)
		{
			return;
		}
		MechaSyncBatchRewardRequest val = MechaSyncBatchRewardRequest.Create();
		val.ActivityId = activityId;
		val.TaskIds.Add((IEnumerable<int>)taskIds);
		Action<IMessage, CallbackStatus> action = (IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MechaSyncBatchRewardResponse val2 = (MechaSyncBatchRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18074);
				}
				else
				{
					ActivityData?.SetTasksTaken(taskIds);
				}
			}
		};
		Net.Instance.Call((ERequestMessageId)26648, (IMessage)(object)val, action, 0);
	}

	protected override bool OnLeaveLevel()
	{
		ClearSpecialWaveTips();
		BattleViewDynamicUIController.Instance.TryDestroyDynamicUI(EBattleViewDynamicUIType.MechaSyncLink);
		PendingSettleContext.Clear();
		if (ActivityData != null)
		{
			ActivityData.ScoreWindowEndTime = 0f;
			ActivityData.CurrentMechaLinkBurstBuffs.Clear();
			ActivityData.CurrentRoleLinkBurstBuffs.Clear();
		}
		return ((ControllerBase)this).OnLeaveLevel();
	}

	private void TryInitSpecialWaveTips()
	{
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (!MechaSyncConfig.Instance.GetMechaSyncLevelsByInstId(instanceId).HasValue)
		{
			return;
		}
		BaseBehaviorTree baseBehaviorTree = InstanceDungeonModel.Instance.GetInstanceDungeonInfo()?.Tree;
		if (baseBehaviorTree != null)
		{
			Blackboard blackBoard = baseBehaviorTree.GetBlackBoard();
			if (!blackBoard.IsSleeping && blackBoard.DungeonId == instanceId && WaveTree != baseBehaviorTree)
			{
				ClearSpecialWaveTips();
				WaveTree = baseBehaviorTree;
				WaveTree.AddTreeVarUpdateDelegate("WaveCount", OnWaveCountChanged);
			}
		}
	}

	private void ClearSpecialWaveTips()
	{
		WaveTree?.RemoveTreeVarUpdateDelegate("WaveCount", OnWaveCountChanged);
		WaveTree = null;
	}

	private void OnWaveCountChanged(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable mechaSyncLevelsByInstId = MechaSyncConfig.Instance.GetMechaSyncLevelsByInstId(instanceId);
		if (mechaSyncLevelsByInstId.HasValue)
		{
			MechaSyncLevels value = mechaSyncLevelsByInstId.Value;
			int normalWaveCount = value.NormalWaveCount;
			if (normalWaveCount > 0 && lastVarDefine != null && lastVarDefine.Int <= normalWaveCount && newVarDefine.Int > normalWaveCount)
			{
				TableTextArgNew mainTextObj = new TableTextArgNew("MechaSync_StartExtraWave");
				GenericPromptController.Instance.ShowPromptByItsType(EPromptSubViewType.DungeonOKPrompt, mainTextObj);
			}
		}
	}

	protected void OnLinkExplosionEndAddBuff()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInMechaSyncDungeon())
		{
			return;
		}
		int newLinkId = BattleLinkModel.Instance.GetNewLinkId();
		Nullable mechaSyncRateByLinkIdAndLevel = MechaSyncConfig.Instance.GetMechaSyncRateByLinkIdAndLevel(newLinkId, -1);
		long? messageId = BattleLinkController.Instance.GetMessageId();
		if (!messageId.HasValue || !mechaSyncRateByLinkIdAndLevel.HasValue)
		{
			return;
		}
		long value = messageId.Value;
		MechaSyncRate value2 = mechaSyncRateByLinkIdAndLevel.Value;
		long[] roleBuffIdsArray = value2.GetRoleBuffIdsArray();
		value2 = mechaSyncRateByLinkIdAndLevel.Value;
		long[] mechaBuffIdsArray = value2.GetMechaBuffIdsArray();
		foreach (EntityHandle teamNormalRoleEntity in SceneTeamModel.Instance.GetTeamNormalRoleEntities(onlyMyRole: true))
		{
			WorldEntity? entity = teamNormalRoleEntity.Entity;
			CharacterBuffComponent characterBuffComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null);
			if (characterBuffComponent != null)
			{
				long[] array = roleBuffIdsArray;
				foreach (long num in array)
				{
					characterBuffComponent.AddBuff(num, new AddBuffParam
					{
						InstigatorId = characterBuffComponent.CreatureDataId,
						Reason = "MechaSyncLinkLink爆发结束增加buff",
						PreMessageId = value
					});
					ActivityData?.CurrentRoleLinkBurstBuffs.Add(num);
				}
			}
		}
		EntityHandle? playerMecha = CharacterUtils.GetPlayerMecha();
		object obj;
		if (playerMecha == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity2 = playerMecha.Entity;
			obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterBuffComponent>() : null);
		}
		CharacterBuffComponent characterBuffComponent2 = (CharacterBuffComponent)obj;
		if (characterBuffComponent2 != null)
		{
			long[] array = mechaBuffIdsArray;
			foreach (long num2 in array)
			{
				characterBuffComponent2.AddBuff(num2, new AddBuffParam
				{
					InstigatorId = characterBuffComponent2.CreatureDataId,
					Reason = "MechaSyncLink爆发结束增加buff",
					PreMessageId = value
				});
				ActivityData?.CurrentMechaLinkBurstBuffs.Add(num2);
			}
		}
	}

	protected void OnLinkExplosionEndClearBuff()
	{
		if (!IsInMechaSyncDungeon())
		{
			return;
		}
		List<long> list = ActivityData?.CurrentRoleLinkBurstBuffs;
		List<long> list2 = ActivityData?.CurrentMechaLinkBurstBuffs;
		List<EntityHandle> teamNormalRoleEntities = SceneTeamModel.Instance.GetTeamNormalRoleEntities(onlyMyRole: true);
		if (list != null)
		{
			foreach (EntityHandle item in teamNormalRoleEntities)
			{
				WorldEntity? entity = item.Entity;
				CharacterBuffComponent characterBuffComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null);
				if (characterBuffComponent == null)
				{
					continue;
				}
				foreach (long item2 in list)
				{
					characterBuffComponent.RemoveBuff(item2, -1, "MechaSyncLink 离开Link爆发状态移除buff");
				}
			}
		}
		ActivityData?.CurrentRoleLinkBurstBuffs?.Clear();
		if (list2 == null)
		{
			return;
		}
		EntityHandle? playerMecha = CharacterUtils.GetPlayerMecha();
		object obj;
		if (playerMecha == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity2 = playerMecha.Entity;
			obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterBuffComponent>() : null);
		}
		CharacterBuffComponent characterBuffComponent2 = (CharacterBuffComponent)obj;
		if (characterBuffComponent2 == null)
		{
			return;
		}
		foreach (long item3 in list2)
		{
			characterBuffComponent2.RemoveBuff(item3, -1, "MechaSyncLink 离开Link爆发状态移除buff");
		}
		ActivityData?.CurrentMechaLinkBurstBuffs?.Clear();
	}

	protected float GetCurrentTime()
	{
		return (float)Time.Instance.FlowTime;
	}

	private void OnNewLinkScoreWindowNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		NewLinkScoreWindowNotify val = (NewLinkScoreWindowNotify)msg;
		if (val != null)
		{
			if (ActivityData != null)
			{
				ActivityData.ScoreWindowEndTime = GetCurrentTime() + (float)val.RemainTime;
			}
			EventSystem.Instance.Emit(EEventName.MechaSyncScoreWindowUpdate, val.LinkId, val.EntityId, val.RemainTime);
		}
	}

	public float GetScoreWindowEndTime()
	{
		return ActivityData?.ScoreWindowEndTime ?? 0f;
	}

	public static ActivityMechaSyncController GetOrCreateInstance()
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
		_Instance = new ActivityMechaSyncController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMechaSyncController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
