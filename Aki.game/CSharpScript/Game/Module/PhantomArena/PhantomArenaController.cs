using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;
using CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena;

[Controller(0)]
public class PhantomArenaController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCardGroupNameRequest_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public string newName;

		public int deckServerId;

		public int activityId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected Obj, but got Unknown
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ErrorCode result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhantomBattleCardGroupNameRequest val = PhantomBattleCardGroupNameRequest.Create();
					val.Name = newName;
					val.Index = deckServerId;
					val.ActivityId = activityId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)15164, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CCardGroupNameRequest_003Ed__35>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhantomBattleCardGroupNameResponse val3 = (PhantomBattleCardGroupNameResponse)val2.GetResult();
				if (val3 == null)
				{
					result = (ErrorCode)3;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 15912);
					result = val3.ErrorCode;
				}
				else
				{
					PhantomBattleCardGroupInfo phantomBattleCardGroupInfo = val3.PhantomBattleCardGroupInfo;
					if (phantomBattleCardGroupInfo == null)
					{
						Log.Instance.Error((ELogModule)272, (ELogAuthor)44, "卡组重命名时服务器返回数据为空", default(ReadOnlySpan<(string, object)>));
						result = val3.ErrorCode;
					}
					else
					{
						PhantomArenaModel.Instance.UpdateProtocolDeckInfo(phantomBattleCardGroupInfo, activityId);
						result = val3.ErrorCode;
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
	private struct _003COnOpenSubView_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName viewName;

		public int activityId;

		private void MoveNext()
		{
			bool result;
			try
			{
				if (viewName == EUiViewName.PhantomArenaEntranceView)
				{
					PhantomArenaModel.Instance.EntranceOpenQueue = true;
					Instance.OpenEntranceViewActivityId = activityId;
					Instance.PostUnlockView();
					result = true;
				}
				else
				{
					result = false;
				}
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
	private struct _003CReChallengeRequestAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PhantomBattleReChallengeResponse> _003C_003Et__builder;

		public int challengeId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomBattleReChallengeResponse result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhantomBattleReChallengeRequest val = PhantomBattleReChallengeRequest.Create();
					val.ChallengeId = challengeId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)19808, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CReChallengeRequestAsync_003Ed__37>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhantomBattleReChallengeResponse val3 = (PhantomBattleReChallengeResponse)val2.GetResult();
				if (val3 == null)
				{
					result = null;
				}
				else
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 17907);
					}
					result = val3;
				}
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

	private bool EventsRegistered;

	private bool NetRegistered;

	private int OpenEntranceViewActivityId;

	private static PhantomArenaController? _Instance;

	public static PhantomArenaController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
		if (!data.GetPreGuideQuestFinishState())
		{
			UiManager.Instance.OpenView(EUiViewName.QuestView, data.GetUnFinishPreGuideQuestId());
		}
		else
		{
			PhantomArenaBattleController.OpenPhantomArenaMapEntrance();
		}
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__5))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.viewName = viewName;
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_SoundRemnantArenaMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new PhantomArenaSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new PhantomArenaActivityData();
	}

	protected override void OnRegisterNetEvent()
	{
		if (!Instance.NetRegistered)
		{
			Net.Instance.Register((ENotifyMessageId)21513, (Action<IMessage, CallbackStatus>)OnChallengeInfoUpdateNotify);
			Net.Instance.Register((ENotifyMessageId)25482, (Action<IMessage, CallbackStatus>)OnChallengeUpdateNotify);
			Net.Instance.Register((ENotifyMessageId)29567, (Action<IMessage, CallbackStatus>)OnMasterInfoNotify);
			Net.Instance.Register((ENotifyMessageId)18778, (Action<IMessage, CallbackStatus>)OnBadgeInfoUpdateNotify);
			Net.Instance.Register((ENotifyMessageId)26951, (Action<IMessage, CallbackStatus>)OnBadgeRewardInfoUpdateNotify);
			Net.Instance.Register((ENotifyMessageId)25746, (Action<IMessage, CallbackStatus>)OnCardRewardInfoUpdateNotify);
			Net.Instance.Register((ENotifyMessageId)19144, (Action<IMessage, CallbackStatus>)OnRoleInfoUpdateNotify);
			Net.Instance.Register((ENotifyMessageId)29619, (Action<IMessage, CallbackStatus>)OnCardInfoUpdateNotify);
			Net.Instance.Register((ENotifyMessageId)24537, (Action<IMessage, CallbackStatus>)OnTaskInfoUpdateNotify);
			Instance.NetRegistered = true;
		}
	}

	protected override void OnUnRegisterNetEvent()
	{
		if (Instance.NetRegistered)
		{
			Net.Instance.UnRegister((ENotifyMessageId)21513);
			Net.Instance.UnRegister((ENotifyMessageId)25482);
			Net.Instance.UnRegister((ENotifyMessageId)29567);
			Net.Instance.UnRegister((ENotifyMessageId)18778);
			Net.Instance.UnRegister((ENotifyMessageId)26951);
			Net.Instance.UnRegister((ENotifyMessageId)25746);
			Net.Instance.UnRegister((ENotifyMessageId)19144);
			Net.Instance.UnRegister((ENotifyMessageId)29619);
			Net.Instance.UnRegister((ENotifyMessageId)24537);
			Instance.NetRegistered = false;
		}
	}

	protected override void OnAddEvents()
	{
		if (!Instance.EventsRegistered)
		{
			EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
			Instance.EventsRegistered = true;
		}
	}

	protected override void OnRemoveEvents()
	{
		if (Instance.EventsRegistered)
		{
			EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
			Instance.EventsRegistered = false;
		}
	}

	private void OnWorldDone()
	{
		Instance.PostUnlockView();
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.PhantomArenaOpen);
	}

	private void OnChallengeInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomBattleChallengeInfoUpdateNotify val = (PhantomBattleChallengeInfoUpdateNotify)msg;
		if (val != null)
		{
			PhantomArenaModel.Instance.UpdateChallengeInfoByNotify(val);
		}
	}

	private void OnChallengeUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomBattleChallengeUpdateNotify val = (PhantomBattleChallengeUpdateNotify)msg;
		if (val == null)
		{
			return;
		}
		int challengeId = val.ChallengeId;
		bool unlock = val.Unlock;
		bool isPassRewarded = val.IsPassRewarded;
		bool isUncover = val.IsUncover;
		PhantomArenaModel.Instance.UpdateChallengeInfoBySettleResult(challengeId, unlock, isPassRewarded, isUncover);
		foreach (PhantomBattleChallengeInfo item in val.ChallengeInfo)
		{
			PhantomArenaModel.Instance.GetPermanentPhantomArenaActivityData()?.UpdateChallengeFinishConditions(item.PhantomBattleChallengeId, (IEnumerable<int>)item.FinishConditions);
		}
	}

	private void OnMasterInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomBattleMasterInfoNotify val = (PhantomBattleMasterInfoNotify)msg;
		if (val != null)
		{
			PhantomArenaModel.Instance.UpdateMasterInfoByNotify(val);
		}
	}

	private void OnBadgeInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomBattleBadgeInfoUpdateNotify val = (PhantomBattleBadgeInfoUpdateNotify)msg;
		if (val == null)
		{
			return;
		}
		PhantomArenaModel.Instance.AddBadgeListByNotify(val);
		foreach (PhantomBattleBadgeInfo phantomBattleBadgeInfo in val.PhantomBattleBadgeInfos)
		{
			PhantomArenaModel.Instance.BadgeUnlockQueue.Add(phantomBattleBadgeInfo.PhantomBattleBadgeId);
		}
		if (!GameModeController.Instance.IsInInstance())
		{
			Instance.PostUnlockView();
		}
	}

	private void OnBadgeRewardInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomBattleBadgeRewardInfoUpdateNotify val = (PhantomBattleBadgeRewardInfoUpdateNotify)msg;
		if (val != null)
		{
			PhantomArenaModel.Instance.UpdateBadgeRewardByNotify(val);
		}
	}

	private void OnCardRewardInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomBattleCardRewardInfoUpdateNotify val = (PhantomBattleCardRewardInfoUpdateNotify)msg;
		if (val != null)
		{
			PhantomArenaModel.Instance.UpdateCardRewardByNotify(val);
		}
	}

	private void OnRoleInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleRoleInfoUpdateNotify val = (PhantomBattleRoleInfoUpdateNotify)msg;
		if (val == null)
		{
			return;
		}
		PhantomArenaModel.Instance.AddRoleByNotify(val);
		if (!GameModeController.Instance.IsInInstance() || Instance.CheckInPhantomArenaDungeon())
		{
			foreach (PhantomBattleRoleInfo phantomBattleRoleInfo in val.PhantomBattleRoleInfos)
			{
				PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(phantomBattleRoleInfo.PhantomBattleRoleId);
				if (!phantomBattleCardRole.IsTrail)
				{
					PhantomArenaModel.Instance.RoleUnlockQueue.Add(phantomBattleRoleInfo.PhantomBattleRoleId);
				}
			}
		}
		if (!GameModeController.Instance.IsInInstance())
		{
			Instance.PostUnlockView();
		}
	}

	public bool CheckInPhantomArenaDungeon()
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
			return valueOrDefault.InstSubType == 36;
		}
		return false;
	}

	private void OnCardInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomBattleCardInfoUpdateNotify val = (PhantomBattleCardInfoUpdateNotify)msg;
		if (val == null)
		{
			return;
		}
		if (!GameModeController.Instance.IsInInstance())
		{
			foreach (PhantomBattleCardInfo phantomBattleCardInfo in val.PhantomBattleCardInfos)
			{
				int phantomBattleCardId = phantomBattleCardInfo.PhantomBattleCardId;
				bool flag = PhantomArenaModel.Instance.IsCardUnlock(phantomBattleCardId);
				bool isUnlock = phantomBattleCardInfo.IsUnlock;
				if (!flag & isUnlock)
				{
					PhantomArenaModel.Instance.CardUnlockQueue.Add(phantomBattleCardId);
				}
				bool flag2 = PhantomArenaModel.Instance.IsCardOutlookUnlock(phantomBattleCardId);
				bool isUnlockOutLook = phantomBattleCardInfo.IsUnlockOutLook;
				if (!flag2 & isUnlockOutLook)
				{
					PhantomArenaModel.Instance.CardOutlookUnlockQueue.Add(phantomBattleCardId);
				}
			}
		}
		PhantomArenaModel.Instance.AddCardListByNotify(val);
		Instance.PostUnlockView();
	}

	private void OnTaskInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomBattleTaskInfoNotify val = (PhantomBattleTaskInfoNotify)msg;
		if (val != null)
		{
			PhantomArenaModel.Instance.UpdateTaskInfo(val);
		}
	}

	public void TaskRewardRequest(int taskId)
	{
		PhantomBattleTaskRewardRequest val = PhantomBattleTaskRewardRequest.Create();
		val.TaskId = taskId;
		Net.Instance.Call((ERequestMessageId)19740, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleTaskRewardResponse val2 = (PhantomBattleTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27739);
				}
				else
				{
					PhantomArenaModel.Instance.UpdateTaskByIds(new List<int> { taskId });
				}
			}
		}), 0);
	}

	public void TaskAllRewardRequest(int taskId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Nullable taskConfigById = PhantomArenaConfig.Instance.GetTaskConfigById(taskId);
		if (!taskConfigById.HasValue)
		{
			return;
		}
		PhantomArenaModel instance = PhantomArenaModel.Instance;
		PhantomBattleTask value = taskConfigById.Value;
		int activityId = value.ActivityId;
		value = taskConfigById.Value;
		List<int> taskIds = instance.GetAllCanReceiveTaskIdsByTabId(activityId, value.TaskType);
		PhantomBattleRepeatedTaskRewardRequest val = PhantomBattleRepeatedTaskRewardRequest.Create();
		val.TaskId.Add((IEnumerable<int>)taskIds);
		Net.Instance.Call((ERequestMessageId)21393, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleRepeatedTaskRewardResponse val2 = (PhantomBattleRepeatedTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20552);
				}
				else
				{
					PhantomArenaModel.Instance.UpdateTaskByIds(taskIds);
				}
			}
		}), 0);
	}

	public void MasterLevelMultiRewardRequest(int[] levelConfigIds, int activityId)
	{
		MulPhantomBattleMasterLevelRewardRequest val = MulPhantomBattleMasterLevelRewardRequest.Create();
		val.PhantomBattleMasterLevelId.Add((IEnumerable<int>)levelConfigIds);
		val.ActivityId = activityId;
		Net.Instance.Call((ERequestMessageId)18678, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MulPhantomBattleMasterLevelRewardResponse val2 = (MulPhantomBattleMasterLevelRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18326);
				}
				else
				{
					PhantomArenaModel.Instance.UpdateMasterLevelByConfigIds(levelConfigIds, activityId);
				}
			}
		}), 0);
	}

	public void BadgeRewardRequest(int[] rewardIds, int activityId)
	{
		PhantomBattleBadgeRewardRequest val = PhantomBattleBadgeRewardRequest.Create();
		val.ActivityId = activityId;
		val.BadgeRewardId.Add((IEnumerable<int>)rewardIds);
		Net.Instance.Call((ERequestMessageId)27870, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleBadgeRewardResponse val2 = (PhantomBattleBadgeRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27739);
				}
				else
				{
					PhantomArenaModel.Instance.UpdateBadgeRewardByIds(new List<int>(rewardIds));
				}
			}
		}), 0);
	}

	public void CardOutLookUpRequest(int cardId, Action<int>? successCallBack = null)
	{
		PhantomBattleCardOutLookUpRequest val = PhantomBattleCardOutLookUpRequest.Create();
		val.CardId = cardId;
		Net.Instance.Call((ERequestMessageId)23339, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleCardOutLookUpResponse val2 = (PhantomBattleCardOutLookUpResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					PhantomArenaModel.Instance.OnCardOutlookUnlock(cardId);
					PhantomArenaModel.Instance.CardOutlookUnlockQueue.Add(cardId);
					Instance.PostUnlockView();
					successCallBack?.Invoke(cardId);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21960);
				}
			}
		}), 0);
	}

	public void CardRewardRequest(int[] rewardIds, int activityId)
	{
		PhantomBattleCardRewardRequest val = PhantomBattleCardRewardRequest.Create();
		val.ActivityId = activityId;
		val.CardRewardId.Add((IEnumerable<int>)rewardIds);
		Net.Instance.Call((ERequestMessageId)28592, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleCardRewardResponse val2 = (PhantomBattleCardRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27739);
				}
				else
				{
					PhantomArenaModel.Instance.UpdateCardRewardByIds(new List<int>(rewardIds));
				}
			}
		}), 0);
	}

	public void RoleRewardRequest(int cardRoleId, Action<int>? successCallBack = null)
	{
		PhantomBattleRoleRewardRequest val = PhantomBattleRoleRewardRequest.Create();
		val.PhantomBattleRoleId = cardRoleId;
		Net.Instance.Call((ERequestMessageId)25585, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleRoleRewardResponse val2 = (PhantomBattleRoleRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					PhantomArenaModel.Instance.OnRoleReward(cardRoleId);
					successCallBack?.Invoke(cardRoleId);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21960);
				}
			}
		}), 0);
	}

	public void CardGroupAddRequest(string name, int[] cardIdList, int activityId, Action<int>? successCallBack = null)
	{
		PhantomBattleCardGroupAddRequest val = PhantomBattleCardGroupAddRequest.Create();
		val.Name = name;
		val.EquipCardIds.Add((IEnumerable<int>)cardIdList);
		val.ActivityId = activityId;
		Net.Instance.Call((ERequestMessageId)18030, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleCardGroupAddResponse val2 = (PhantomBattleCardGroupAddResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					if (val2.PhantomBattleCardGroupInfo == null)
					{
						Log.Instance.Error((ELogModule)272, (ELogAuthor)44, "创建卡组时服务器返回数据为空", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						PhantomBattleCardGroupInfo phantomBattleCardGroupInfo = val2.PhantomBattleCardGroupInfo;
						PhantomArenaModel.Instance.AddProtocolDeckInfo(phantomBattleCardGroupInfo, activityId);
						successCallBack?.Invoke(phantomBattleCardGroupInfo.Index);
					}
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22075);
				}
			}
		}), 0);
	}

	public void CardGroupDeleteRequest(int deckServerId, int activityId, Action<int>? successCallBack = null)
	{
		PhantomBattleCardGroupDeleteRequest val = PhantomBattleCardGroupDeleteRequest.Create();
		val.Index = deckServerId;
		val.ActivityId = activityId;
		Net.Instance.Call((ERequestMessageId)15103, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleCardGroupDeleteResponse val2 = (PhantomBattleCardGroupDeleteResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					PhantomArenaModel.Instance.UpdateDeckList((IReadOnlyList<PhantomBattleCardGroupInfo>)val2.PhantomBattleCardGroupInfo, activityId);
					PhantomArenaModel.Instance.SetLastUsedCardDeckServerId(val2.LastUseCardGroupIndex, activityId);
					successCallBack?.Invoke(deckServerId);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22710);
				}
			}
		}), 0);
	}

	public void CardGroupUpdateRequest(int deckServerId, int[] cardIds, int activityId, Action<int>? successCallBack = null)
	{
		PhantomBattleCardGroupUpdateRequest val = PhantomBattleCardGroupUpdateRequest.Create();
		val.Index = deckServerId;
		val.EquipCardIds.Add((IEnumerable<int>)cardIds);
		val.ActivityId = activityId;
		Net.Instance.Call((ERequestMessageId)17944, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleCardGroupUpdateResponse val2 = (PhantomBattleCardGroupUpdateResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					PhantomBattleCardGroupInfo phantomBattleCardGroupInfo = val2.PhantomBattleCardGroupInfo;
					if (phantomBattleCardGroupInfo == null)
					{
						Log.Instance.Error((ELogModule)272, (ELogAuthor)44, "更新卡组时服务器返回数据为空", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						PhantomArenaModel.Instance.UpdateProtocolDeckInfo(phantomBattleCardGroupInfo, activityId);
						successCallBack?.Invoke(deckServerId);
					}
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20726);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CCardGroupNameRequest_003Ed__35))]
	public UniTask<ErrorCode> CardGroupNameRequest(string newName, int deckServerId, int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCardGroupNameRequest_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj.newName = newName;
		obj.deckServerId = deckServerId;
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCardGroupNameRequest_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CardUnlockRequest(int cardId, Action<int>? successCallBack = null)
	{
		PhantomBattleCardUnlockRequest val = PhantomBattleCardUnlockRequest.Create();
		val.CardId = cardId;
		Net.Instance.Call((ERequestMessageId)23354, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleCardUnlockResponse val2 = (PhantomBattleCardUnlockResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28701);
				}
				else
				{
					successCallBack?.Invoke(cardId);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CReChallengeRequestAsync_003Ed__37))]
	public UniTask<PhantomBattleReChallengeResponse?> ReChallengeRequestAsync(int challengeId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CReChallengeRequestAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<PhantomBattleReChallengeResponse>.Create();
		obj.challengeId = challengeId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReChallengeRequestAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool PostUnlockView()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.PhantomArenaRoleUnlockView) || UiManager.Instance.IsViewOpen(EUiViewName.PhantomArenaBadgeUnlockView) || UiManager.Instance.IsViewOpen(EUiViewName.PhantomArenaCardsRewardView) || UiManager.Instance.IsViewOpen(EUiViewName.PhantomArenaCardOutlookRewardView))
		{
			return false;
		}
		if (GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		if (PhantomArenaModel.Instance.RoleUnlockQueue.Count > 0)
		{
			UiManager.Instance.OpenView(EUiViewName.PhantomArenaRoleUnlockView);
			return true;
		}
		List<int> cardUnlockQueue = PhantomArenaModel.Instance.CardUnlockQueue;
		if (cardUnlockQueue.Count > 0)
		{
			Action callbackClose = () =>
			{
				Instance.PostUnlockView();
			};
			PhantomArenaBattleController.Instance.PhantomBattleResultShowCards(cardUnlockQueue, callbackClose);
			return true;
		}
		if (PhantomArenaModel.Instance.CardOutlookUnlockQueue.Count > 0)
		{
			UiManager.Instance.OpenView(EUiViewName.PhantomArenaCardOutlookRewardView);
			return true;
		}
		if (PhantomArenaModel.Instance.BadgeUnlockQueue.Count > 0)
		{
			UiManager.Instance.OpenView(EUiViewName.PhantomArenaBadgeUnlockView);
			return true;
		}
		if (PhantomArenaModel.Instance.EntranceOpenQueue && Instance.OpenEntranceViewActivityId != 0)
		{
			UiManager.Instance.OpenView(EUiViewName.PhantomArenaEntranceView, Instance.OpenEntranceViewActivityId);
			PhantomArenaModel.Instance.EntranceOpenQueue = false;
			Instance.OpenEntranceViewActivityId = 0;
			return true;
		}
		return true;
	}

	public void OpenPhantomArenaConfirmBoxView(ConfirmBoxDataNew data, bool isNew = false)
	{
		data.CustomPopType = EUiBehaviourPopType.PhantomArenaSmall;
		if (isNew)
		{
			data.CustomResourceId = "UiItem_SoundRemnantArenaTipsInfo_New";
		}
		else
		{
			data.CustomResourceId = "UiItem_SoundRemnantArenaTipsInfo";
		}
		ConfirmBoxController.Instance.ShowConfirmBoxNew(data);
	}

	public void UpdateCardDetailLockState(UpdateCardDetailLockStateContext context)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		if (context.IsUnLocked)
		{
			context.UnlockBtnItem.SetActive(visibility: false);
			((UUIItem)context.TipText).SetUIActive(false);
			context.LockTipItem.SetUIActive(false);
			return;
		}
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(context.CardId);
		if (!phantomBattleCardConfig.EnableBuy)
		{
			context.LockTipItem.SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(context.LockTipText, phantomBattleCardConfig.ConditionDesc);
			((UUIItem)context.TipText).SetUIActive(false);
			context.UnlockBtnItem.SetActive(visibility: false);
			return;
		}
		EFunctionType functionId = (PhantomArenaModel.Instance.IsNewPhantomArenaActivity(phantomBattleCardConfig.ActivityId) ? EFunctionType.PermanentPhantomArenaCardUnlock : EFunctionType.PhantomArenaCardUnlock);
		if (!FunctionModel.Instance.IsOpen(functionId))
		{
			((UUIItem)context.TipText).SetUIActive(false);
			context.LockTipItem.SetUIActive(false);
			context.UnlockBtnItem.SetActive(visibility: true);
			context.UnlockBtnItem.SetEnableClick(state: false);
			context.UnlockBtnItem.SetLocalTextNew("GenericPrompt_Unlocked_TipsText");
			return;
		}
		int itemId = phantomBattleCardConfig.UnlockConsumeItems()[0].ItemId;
		int count = phantomBattleCardConfig.UnlockConsumeItems()[0].Count;
		bool flag = InventoryModel.Instance.GetItemCountByConfigId(itemId) >= count;
		((UUIItem)context.TipText).SetUIActive(true);
		context.LockTipItem.SetUIActive(false);
		context.UnlockBtnItem.SetActive(visibility: true);
		context.UnlockBtnItem.SetEnableClick(flag);
		context.UnlockBtnItem.SetRedDotVisible(context.ShowUnlockRedDotWhenCanUnlock & flag);
		context.UnlockBtnItem.SetLocalTextNew("PhantomBattle_1010");
		ItemInfo value = ItemConfig.Instance.GetConfig(itemId).Value;
		string iconSmall = value.IconSmall;
		string textStringId = (flag ? "PhantomBattle_1012" : "PhantomBattle_1011");
		LguiUtil.Instance.SetLocalTextNew(context.TipText, textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { iconSmall, count }));
	}

	public void ReportDeckUpdate(PhantomArenaReportDeckUpdateContext context)
	{
		PhantomArenaDeckUpdateEvent phantomArenaDeckUpdateEvent = new PhantomArenaDeckUpdateEvent();
		DeckInfo deckInfo = context.DeckInfo;
		phantomArenaDeckUpdateEvent.i_activity_id = context.ActivityId;
		phantomArenaDeckUpdateEvent.i_deck_order = deckInfo.GetDeckServerId() + 1;
		phantomArenaDeckUpdateEvent.s_deck_name = deckInfo.GetDeckName();
		phantomArenaDeckUpdateEvent.i_operation = (int)context.Operation;
		List<DeckCardSlotInfo> cardSlotList = deckInfo.GetCardSlotList();
		Dictionary<int, PhantomArenaReportCardInfo> dictionary = new Dictionary<int, PhantomArenaReportCardInfo>();
		foreach (DeckCardSlotInfo item in cardSlotList)
		{
			int cardId = item.CardId;
			int cost = item.Cost;
			if (!dictionary.TryGetValue(cost, out var value))
			{
				value = (dictionary[cost] = new PhantomArenaReportCardInfo(cost));
			}
			for (int i = 0; i < item.Count; i++)
			{
				value.CardIdList.Add(cardId);
			}
		}
		PhantomArenaReportCardInfo[] array = new PhantomArenaReportCardInfo[dictionary.Count];
		dictionary.Values.CopyTo(array, 0);
		phantomArenaDeckUpdateEvent.o_deck_info = array;
		phantomArenaDeckUpdateEvent.i_build_id = context.LastQuicklyBuildId;
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, int> quicklyBuildDeckUseTime in context.QuicklyBuildDeckUseTimes)
		{
			if (quicklyBuildDeckUseTime.Value > 0)
			{
				list.Add($"{quicklyBuildDeckUseTime.Key}:{quicklyBuildDeckUseTime.Value}");
			}
		}
		phantomArenaDeckUpdateEvent.o_build_click = string.Join("", list);
		phantomArenaDeckUpdateEvent.i_deck_status = (deckInfo.GetCanUse() ? 1 : 0);
		int fieldCardConditionCurNum = deckInfo.GetFieldCardConditionCurNum();
		int fieldCardConditionTargetNum = deckInfo.GetFieldCardConditionTargetNum();
		phantomArenaDeckUpdateEvent.i_special_effect = ((fieldCardConditionTargetNum != 0 && fieldCardConditionCurNum >= fieldCardConditionTargetNum) ? 1 : 0);
		LogReportController.Instance.LogReport(phantomArenaDeckUpdateEvent);
	}

	public void OpenDeckBuilderCardInfoViewWithoutOutlookTab(int cardId)
	{
		DeckBuilderCardInfoViewData param = new DeckBuilderCardInfoViewData
		{
			CurCardId = cardId,
			NeedOutlookTab = false
		};
		UiManager.Instance.OpenView(EUiViewName.DeckBuilderCardInfoView, param);
	}

	public void RequestCheckCardSkillUnlock(DeckInfo deckInfo, Action<PhantomBattleCheckCardSkillUnlockResponse> callback)
	{
		if (deckInfo.GetFieldCardSlot() == null)
		{
			return;
		}
		PhantomBattleCheckCardSkillUnlockRequest val = PhantomBattleCheckCardSkillUnlockRequest.Create();
		List<int> cardIdList = deckInfo.GetCardIdList();
		val.CardConfig.Add((IEnumerable<int>)cardIdList);
		Net.Instance.Call((ERequestMessageId)27930, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleCheckCardSkillUnlockResponse val2 = (PhantomBattleCheckCardSkillUnlockResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29485);
				}
				else
				{
					deckInfo.SetFieldCardConditionProgress(val2.CurNum, val2.TargetNum);
					callback(val2);
				}
			}
		}), 0);
	}

	public void CreateTempActivityData()
	{
		ActivityData val = ActivityData.Create();
		val.Id = 105200001;
		val.Type = (ActivityType)52;
		val.PhantomBattleActivityInfo = PhantomBattleActivityInfo.Create();
		ActivityModel.Instance.OnActivityUpdate(new ActivityData[1] { val });
	}

	public static PhantomArenaController GetOrCreateInstance()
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
		_Instance = new PhantomArenaController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhantomArenaController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
