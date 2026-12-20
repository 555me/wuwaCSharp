using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.BossRush;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

[Controller(0)]
public class BossRushController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenBossRushView_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int activityId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_00dd;
				}
				if (ActivityModel.Instance.GetActivityById(activityId) is BossRushData bossRushData)
				{
					bossRushData.CacheCurrentOpenBossNum();
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, bossRushData.Id);
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					UiManager.Instance.OpenView(EUiViewName.BossRushMainView, activityId, (bool isSuccess, int viewId) =>
					{
						customPromise.SetResult(isSuccess);
					});
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenBossRushView_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_00dd;
				}
				result = false;
				goto end_IL_0007;
				IL_00dd:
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
	private struct _003COpenDefaultBossRushView_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Dictionary<int, ActivityBaseData>.ValueCollection.Enumerator _003C_003E7__wrap1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if (num != 0)
				{
					Dictionary<int, ActivityBaseData> allActivityMap = ActivityModel.Instance.GetAllActivityMap();
					_003C_003E7__wrap1 = allActivityMap.Values.GetEnumerator();
				}
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00a8;
					}
					while (_003C_003E7__wrap1.MoveNext())
					{
						if (!(_003C_003E7__wrap1.Current is BossRushData bossRushData))
						{
							continue;
						}
						val = Instance.OpenBossRushView(bossRushData.Id).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenDefaultBossRushView_003Ed__27>(ref val, ref this);
							return;
						}
						goto IL_00a8;
					}
					goto end_IL_0027;
					IL_00a8:
					result = val.GetResult();
					goto end_IL_0007;
					end_IL_0027:;
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
				Log.Instance.Info((ELogModule)202, (ELogAuthor)28, "找不到BossRush活动", default(ReadOnlySpan<(string, object)>));
				result = false;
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
	private struct _003CRefreshBossRushBuffInGame_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					BossRushChooseBuffRequest val = BossRushChooseBuffRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)18907, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRefreshBossRushBuffInGame_003Ed__29>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BossRushChooseBuffResponse val3 = (BossRushChooseBuffResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 26123);
					result = false;
				}
				else
				{
					RepeatedField<int> val4 = ((val3 != null) ? val3.BuffIds : null);
					BossRushModel.Instance.ChoseBuffInGameHandleList = ((val4 == null) ? new List<int>() : new List<int>((IEnumerable<int>)val4));
					result = true;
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
	private struct _003CRequestBossRushChooseBuffInGame_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int index;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					BossRushBuffChooseResultRequest val = BossRushBuffChooseResultRequest.Create();
					val.Index = index;
					val2 = Net.Instance.CallAsync((ERequestMessageId)21578, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestBossRushChooseBuffInGame_003Ed__30>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BossRushBuffChooseResultResponse val3 = (BossRushBuffChooseResultResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 26579);
					result = false;
				}
				else
				{
					result = true;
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

	private const int SENDCD = 1000;

	private float LastRequestBossRushTime;

	private static BossRushController? _Instance;

	public static BossRushController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityBossrush";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new BossRushSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new BossRushData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)24591, (Action<IMessage, CallbackStatus>)OnChallengeEndNotify);
		Net.Instance.Register((ENotifyMessageId)27508, (Action<IMessage, CallbackStatus>)OnBossRushLevelInfoNotify);
		Net.Instance.Register((ENotifyMessageId)21781, (Action<IMessage, CallbackStatus>)OnBossRushFailNotify);
		Net.Instance.Register((ENotifyMessageId)28035, (Action<IMessage, CallbackStatus>)OnBossRushTaskUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)19505, (Action<IMessage, CallbackStatus>)OnBossRushSelectBuffNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24591);
		Net.Instance.UnRegister((ENotifyMessageId)27508);
		Net.Instance.UnRegister((ENotifyMessageId)21781);
		Net.Instance.UnRegister((ENotifyMessageId)28035);
		Net.Instance.UnRegister((ENotifyMessageId)19505);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.LeaveInstanceDungeonConfirm, (Action)OnLeaveInstanceDungeonConfirm);
		EventSystem.Instance.Add<ErrorCode>(EEventName.EnterInstanceDungeonFail, EnterInstanceDungeonFail);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.LeaveInstanceDungeonConfirm, (Action)OnLeaveInstanceDungeonConfirm);
		EventSystem.Instance.Remove(EEventName.EnterInstanceDungeonFail, (Delegate)new Action<ErrorCode>(EnterInstanceDungeonFail));
	}

	private void OnLeaveInstanceDungeonConfirm()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType == 20)
			{
				Instance.RequestSettlement();
			}
		}
	}

	private void EnterInstanceDungeonFail(ErrorCode errorCode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if ((int)errorCode == 2200013)
		{
			EventSystem.Instance.Emit(EEventName.BossRushBuffTabChange, 0);
		}
		if ((int)errorCode == 2500055)
		{
			EventSystem.Instance.Emit(EEventName.BossRushBuffTabChange, 1);
		}
	}

	private void CheckIfNewBossRushOpen()
	{
		foreach (int currentOpenBossRushActivityId in BossRushModel.Instance.CurrentOpenBossRushActivityIds)
		{
			if (ActivityModel.Instance.GetActivityById(currentOpenBossRushActivityId) is BossRushData bossRushData)
			{
				bossRushData.CheckIfNewBossRushOpen();
			}
		}
	}

	private void OnBossRushLevelInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BossRushLevelInfoNotify val = (BossRushLevelInfoNotify)msg;
		if (ActivityModel.Instance.GetActivityById(val.ActivityId) is BossRushData bossRushData)
		{
			int[] array = new int[val.UnlockedBuffIndices.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = val.UnlockedBuffIndices[i];
			}
			bossRushData.PhraseLevelInfo(array, (IReadOnlyList<BossRushLevelData>)val.BossRushLevelInfo);
			bossRushData.PhraseRewardInfo((IReadOnlyList<BossRushScoreRewardData>)val.BossRushScoreScoreRewardInfo);
			bossRushData.CheckIfNewBossRushOpen();
			EventSystem.Instance.Emit(EEventName.BossRushDataUpdate);
			if (UiManager.Instance.IsViewOpen(EUiViewName.ActivityRewardPopUpView))
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRewardPopUpView, bossRushData.GetRewardViewData());
			}
			EventSystem.Instance.Emit(EEventName.BossRefreshBossRushRewardRedDot, val.ActivityId);
		}
	}

	private void OnBossRushSelectBuffNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BossRushSelectBuffNotify val = (BossRushSelectBuffNotify)msg;
		if (ActivityModel.Instance.GetActivityById(val.ActivityId) is BossRushData bossRushData)
		{
			int[] array = new int[val.SelectBuffIndices.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = val.SelectBuffIndices[i];
			}
			bossRushData.SetInsSelectedBuffIdMap(val.InstId, array);
		}
	}

	public int GetBossRushSelectedBuffId(int instanceId)
	{
		foreach (ActivityBaseData value in ActivityModel.Instance.GetAllActivityMap().Values)
		{
			if (value is BossRushData bossRushData && bossRushData.GetBossRushLevelDetailInfoById(instanceId) != null)
			{
				int[] insSelectedBuffId = bossRushData.GetInsSelectedBuffId(instanceId);
				if (insSelectedBuffId.Length != 0)
				{
					return insSelectedBuffId[0];
				}
			}
		}
		return 0;
	}

	private void OnBossRushTaskUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		BossRushTaskUpdateNotify val = (BossRushTaskUpdateNotify)msg;
		List<int> list = new List<int>();
		foreach (ActivityTask activityTask in val.ActivityTasks)
		{
			BossRushTaskConfig bossRushTaskConfig = BossRushConfig.Instance.GetBossRushTaskConfig(activityTask.Id);
			int activityId = bossRushTaskConfig.ActivityId;
			if (ActivityModel.Instance.GetActivityById(activityId) is BossRushData bossRushData)
			{
				bossRushData.RefreshSingleTaskData(activityTask);
				if (!list.Contains(activityId))
				{
					list.Add(activityId);
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.BossRushTaskStateChanged);
		EventSystem.Instance.Emit(EEventName.BossRefreshBossRushReward);
		foreach (int item in list)
		{
			EventSystem.Instance.Emit(EEventName.BossRefreshBossRushRewardRedDot, item);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, item);
		}
	}

	private void OnBossRushFailNotify(IMessage? msg, CallbackStatus? _2)
	{
		List<IRewardExploreConfirmButton> list = new List<IRewardExploreConfirmButton>();
		Action<int> onClickedCallback = (int num) =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
		};
		list.Add(new RewardExploreConfirmButtonData
		{
			ButtonTextId = "BossRushFailLeave",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = true,
			OnClickedCallback = onClickedCallback
		});
		ItemRewardModel.Instance.ClearCurrentRewardData();
		RewardData<IExploreRewardInfo> rewardData = ItemRewardModel.Instance.RefreshExploreRewardDataFromConfig(3015, isSuccess: false, null, null, null, list);
		ItemRewardController.Instance.Open(rewardData);
	}

	private void OnChallengeEndNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BossRushResultNotify val = (BossRushResultNotify)msg;
		CheckIfNewBossRushOpen();
		bool flag = true;
		RewardData<IExploreRewardInfo> rewardData = CreateExploreData(flag ? 3016 : 3015, flag, null, val);
		ReachTargetData reachTargetData = new ReachTargetData();
		List<IRewardExploreTargetReached> list = new List<IRewardExploreTargetReached>();
		RewardExploreTargetReachedData rewardExploreTargetReachedData = new RewardExploreTargetReachedData();
		int num = 1;
		List<string> list2 = new List<string>(num);
		CollectionsMarshal.SetCount(list2, num);
		Span<string> span = CollectionsMarshal.AsSpan(list2);
		int index = 0;
		span[index] = val.KilMonsterScore.ToString();
		rewardExploreTargetReachedData.Target = list2;
		rewardExploreTargetReachedData.DescriptionTextId = "BossRushMonsterScoreTips";
		rewardExploreTargetReachedData.IsReached = false;
		RewardExploreTargetReachedData item = rewardExploreTargetReachedData;
		list.Add(item);
		RewardExploreTargetReachedData rewardExploreTargetReachedData2 = new RewardExploreTargetReachedData();
		index = 1;
		List<string> list3 = new List<string>(index);
		CollectionsMarshal.SetCount(list3, index);
		span = CollectionsMarshal.AsSpan(list3);
		num = 0;
		span[num] = val.TimerScore.ToString();
		rewardExploreTargetReachedData2.Target = list3;
		rewardExploreTargetReachedData2.DescriptionTextId = "BossRushTimeScoreTips";
		rewardExploreTargetReachedData2.IsReached = false;
		RewardExploreTargetReachedData item2 = rewardExploreTargetReachedData2;
		list.Add(item2);
		RewardExploreTargetReachedData rewardExploreTargetReachedData3 = new RewardExploreTargetReachedData();
		num = 1;
		List<string> list4 = new List<string>(num);
		CollectionsMarshal.SetCount(list4, num);
		span = CollectionsMarshal.AsSpan(list4);
		index = 0;
		span[index] = val.TechnicalScore.ToString();
		rewardExploreTargetReachedData3.Target = list4;
		rewardExploreTargetReachedData3.DescriptionTextId = "BossRushTechScoreTips";
		rewardExploreTargetReachedData3.IsReached = false;
		RewardExploreTargetReachedData item3 = rewardExploreTargetReachedData3;
		list.Add(item3);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Text_Second_Text", (string)null);
		RewardExploreTargetReachedData rewardExploreTargetReachedData4 = new RewardExploreTargetReachedData();
		index = 1;
		List<string> list5 = new List<string>(index);
		CollectionsMarshal.SetCount(list5, index);
		span = CollectionsMarshal.AsSpan(list5);
		num = 0;
		span[num] = val.LeftTime + localTextNew;
		rewardExploreTargetReachedData4.Target = list5;
		rewardExploreTargetReachedData4.DescriptionTextId = "BossRushLeftTimeTips";
		rewardExploreTargetReachedData4.IsReached = false;
		RewardExploreTargetReachedData item4 = rewardExploreTargetReachedData4;
		list.Add(item4);
		reachTargetData.TargetReached = list;
		int num2 = val.KilMonsterScore + val.TimerScore + val.TechnicalScore;
		bool ifNewRecord = num2 > val.HighScore;
		reachTargetData.IfNewRecord = ifNewRecord;
		reachTargetData.FullScore = num2;
		rewardData.SetScoreReached(reachTargetData);
		ItemRewardController.Instance.Open(rewardData);
		TowerController.Instance.ClearAllHatredInTower();
	}

	private RewardData<IExploreRewardInfo>? CreateExploreData(int configId, bool isSuccess, Action? onCloseCallback, BossRushResultNotify notify)
	{
		List<IRewardExploreConfirmButton> list = new List<IRewardExploreConfirmButton>();
		list.Add(new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Text_ButtonTextConfirmResult_Text",
			DescriptionTextId = null,
			IsTimeDownCloseView = true,
			IsClickedCloseView = false,
			OnClickedCallback = (int _) =>
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				Instance.OpenDefaultBossRushView();
			}
		});
		bool flag = notify.HighScore > 0;
		RewardExploreConfirmButtonData rewardExploreConfirmButtonData = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Text_ButtonTextChallengeOneMore_Text",
			DescriptionTextId = (flag ? "BossRushCurrentHighScore" : null)
		};
		int num = 1;
		List<object> list2 = new List<object>(num);
		CollectionsMarshal.SetCount(list2, num);
		Span<object> span = CollectionsMarshal.AsSpan(list2);
		int index = 0;
		span[index] = notify.HighScore;
		rewardExploreConfirmButtonData.DescriptionArgs = list2;
		rewardExploreConfirmButtonData.IsTimeDownCloseView = false;
		rewardExploreConfirmButtonData.IsClickedCloseView = false;
		rewardExploreConfirmButtonData.OnClickedCallback = (int _) =>
		{
			if (ActivityModel.Instance.GetActivityById(notify.ActivityId) is BossRushData bossRushData)
			{
				BossRushLevelDetailInfo bossRushLevelDetailInfoById = bossRushData.GetBossRushLevelDetailInfoById(notify.InstId);
				if (bossRushLevelDetailInfoById != null)
				{
					Instance.RequestStartBossRushByTeamData(bossRushLevelDetailInfoById.ConvertToTeamInfo());
				}
			}
		};
		list.Add(rewardExploreConfirmButtonData);
		ItemRewardModel.Instance.ClearCurrentRewardData();
		return ItemRewardModel.Instance.RefreshExploreRewardDataFromConfig(configId, isSuccess, null, null, null, list, null, null, onCloseCallback);
	}

	public void RequestStartBossRushByTeamData(BossRushTeamInfo data)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		List<BuffSelection> list = new List<BuffSelection>();
		foreach (BossRushBuffInfo item2 in data.GetPrepareSelectBuff())
		{
			BuffSelection val = BuffSelection.Create();
			val.BuffId = item2.BuffId;
			val.Slot = item2.Slot;
			val.BuffSelectionStatus = item2.State;
			list.Add(val);
		}
		List<int> list2 = new List<int>();
		foreach (BossRushBuffInfo item3 in data.GetPrepareSelectScoreBuff())
		{
			if (item3.BuffId > 0)
			{
				list2.Add(item3.BuffId);
			}
		}
		List<int> list3 = new List<int>();
		int[] currentTeamMembers = data.GetCurrentTeamMembers();
		foreach (int item in currentTeamMembers)
		{
			list3.Add(item);
		}
		int activityId = data.ActivityId;
		Instance.RequestStartBossRush(activityId, data.GetCurrentSelectLevel().GetInstanceDungeonId(), list.ToArray(), list2.ToArray(), list3.ToArray());
	}

	public void RequestBossRushTaskReward(int activityId)
	{
		BossRushBatchClaimRewardRequest val = BossRushBatchClaimRewardRequest.Create();
		val.ActivityId = activityId;
		if (!(ActivityModel.Instance.GetActivityById(activityId) is BossRushData bossRushData))
		{
			return;
		}
		val.TaskRewardIds.AddRange((IEnumerable<int>)bossRushData.GetFinishAndUnclaimedTaskList());
		Net.Instance.Call((ERequestMessageId)18892, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			BossRushBatchClaimRewardResponse val2 = (BossRushBatchClaimRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22833);
			}
			EventSystem.Instance.Emit(EEventName.BossRefreshBossRushRewardRedDot, activityId);
			EventSystem.Instance.Emit(EEventName.BossRefreshBossRushReward);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
		}), 0);
	}

	public void RequestStartBossRush(int id, int instanceDungeonId, BuffSelection[] buff, int[] scoreBuff, int[] role)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Invalid comparison between Unknown and I4
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		if (LastRequestBossRushTime != 0f && Time.Instance.Now - (double)LastRequestBossRushTime <= 1000.0)
		{
			return;
		}
		LastRequestBossRushTime = (float)Time.Instance.Now;
		List<BuffSelection> list = new List<BuffSelection>();
		List<BossRushBuffInfo> currentSelectBuff = BossRushModel.Instance.GetBossRushTeamInfoByActivityId(id).GetCurrentSelectBuff();
		foreach (BuffSelection val in buff)
		{
			if ((int)val.BuffSelectionStatus != 0)
			{
				list.Add(val);
				continue;
			}
			BuffSelection val2 = BuffSelection.Create();
			val2.BuffId = val.BuffId;
			val2.Slot = val.Slot;
			val2.BuffSelectionStatus = (BossRushBuffSelectionStatus)(val.BuffId != 0);
			list.Add(val2);
		}
		foreach (BossRushBuffInfo item in currentSelectBuff)
		{
			if ((int)item.State == 3)
			{
				BuffSelection val3 = BuffSelection.Create();
				val3.BuffId = item.BuffId;
				val3.Slot = item.Slot;
				val3.BuffSelectionStatus = (BossRushBuffSelectionStatus)3;
				list.Add(val3);
			}
		}
		Nullable bossRushByActivityIdAndInstanceId = BossRushConfig.Instance.GetBossRushByActivityIdAndInstanceId(id, instanceDungeonId);
		BossRushCtx val4 = BossRushCtx.Create();
		val4.ActivityId = id;
		int id2;
		if (!bossRushByActivityIdAndInstanceId.HasValue)
		{
			id2 = 0;
		}
		else
		{
			BossRushActivity valueOrDefault = bossRushByActivityIdAndInstanceId.GetValueOrDefault();
			id2 = valueOrDefault.Id;
		}
		val4.Id = id2;
		val4.BuffSelections.AddRange((IEnumerable<BuffSelection>)list);
		val4.ScoreBuff.AddRange((IEnumerable<int>)scoreBuff);
		InstanceDungeonModel.Instance.InstanceEnterContentText.BossRushCtx = val4;
		InstanceDungeonController.Instance.PrewarTeamFightRequest(instanceDungeonId, new List<int>(role));
	}

	public void RequestSettlement()
	{
		BossRushSettlementRequest val = BossRushSettlementRequest.Create();
		Net.Instance.Call((ERequestMessageId)23503, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			BossRushSettlementResponse val2 = (BossRushSettlementResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28534);
			}
		}), 0);
	}

	public void RequestGetBossRushReward(int activityId, int rewardId, BossRushRewardType type)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		BossRushClaimRewardRequest val = BossRushClaimRewardRequest.Create();
		val.ActivityId = activityId;
		val.RewardId = rewardId;
		val.RewardType = type;
		Net.Instance.Call((ERequestMessageId)19738, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			BossRushClaimRewardResponse val2 = (BossRushClaimRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20673);
			}
			EventSystem.Instance.Emit(EEventName.BossRefreshBossRushRewardRedDot, activityId);
			EventSystem.Instance.Emit(EEventName.BossRefreshBossRushReward);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
		}), 0);
	}

	public void RequestGetBossRushLevelReward(int activityId, int configId, int levelId, int index)
	{
		BossRushLevelScoreRewardRequest val = BossRushLevelScoreRewardRequest.Create();
		val.BossRushActivityId = configId;
		val.Index = index;
		Net.Instance.Call((ERequestMessageId)27032, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			BossRushLevelScoreRewardResponse val2 = (BossRushLevelScoreRewardResponse)msg;
			if ((int)val2.Error != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Error, 20673);
			}
			if (ActivityModel.Instance.GetActivityById(activityId) is BossRushData bossRushData)
			{
				bossRushData.SetRewardStateClaimed(levelId, index);
				EventSystem.Instance.Emit(EEventName.BossRefreshBossRushRewardRedDot, activityId);
				EventSystem.Instance.Emit(EEventName.BossRefreshBossRushReward);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003COpenDefaultBossRushView_003Ed__27))]
	public UniTask<bool> OpenDefaultBossRushView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenDefaultBossRushView_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenDefaultBossRushView_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenBossRushView_003Ed__28))]
	public UniTask<bool> OpenBossRushView(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenBossRushView_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenBossRushView_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshBossRushBuffInGame_003Ed__29))]
	public UniTask<bool> RefreshBossRushBuffInGame()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBossRushBuffInGame_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBossRushBuffInGame_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestBossRushChooseBuffInGame_003Ed__30))]
	public UniTask<bool> RequestBossRushChooseBuffInGame(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestBossRushChooseBuffInGame_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestBossRushChooseBuffInGame_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static BossRushController GetOrCreateInstance()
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
		_Instance = new BossRushController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BossRushController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
