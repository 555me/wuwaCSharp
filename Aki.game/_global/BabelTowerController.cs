using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.TrainingDegree;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

[Controller(0)]
public class BabelTowerController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandleHardLevelPassSettle_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerController _003C_003E4__this;

		public BabelTowerInstanceData instData;

		public int levelId;

		public int curStarNum;

		public int targetStarNum;

		public int instId;

		public BabelActivitySettleInfoNotify response;

		private BabelTowerData _003Cdata_003E5__2;

		private string _003CtraceId_003E5__3;

		private int _003ColdLevelRank_003E5__4;

		private int _003ColdTotalRank_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerController babelTowerController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cdata_003E5__2 = babelTowerController.GetBabelTowerData();
					_003CtraceId_003E5__3 = instData.TraceId;
					_003ColdLevelRank_003E5__4 = _003Cdata_003E5__2.GetOldLevelRank(levelId);
					_003ColdTotalRank_003E5__5 = _003Cdata_003E5__2.GetOldTotalRank();
					UniTask val = babelTowerController.RequestRankDataList(_003Cdata_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleHardLevelPassSettle_003Ed__37>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				EventSystem.Instance.Emit(EEventName.BabelTowerRefreshLevelInfo);
				int newLevelRank = _003Cdata_003E5__2.CalcMyRankFromRawData(isLevelRank: true, levelId);
				int newTotalRank = _003Cdata_003E5__2.CalcMyRankFromRawData(isLevelRank: false, levelId);
				babelTowerController.ReportBabelTowerRankChange(levelId, curStarNum, targetStarNum, instId, _003CtraceId_003E5__3, _003ColdLevelRank_003E5__4, newLevelRank, _003ColdTotalRank_003E5__5, newTotalRank);
				BabelTowerSettlementViewData param = new BabelTowerSettlementViewData
				{
					LevelId = levelId,
					StarNum = curStarNum,
					PassDate = MathUtils.Instance.LongToBigInt(response.PassTime),
					PassTime = response.UseTime,
					TeamRoleIdList = SceneTeamModel.Instance.GetTeamNormalRoleConfigIdList(),
					BuffIdList = instData.BuffSelection,
					DeTermIdList = instData.DeTermIdList,
					OldLevelRank = _003ColdLevelRank_003E5__4,
					NewLevelRank = newLevelRank,
					OldTotalRank = _003ColdTotalRank_003E5__5,
					NewTotalRank = newTotalRank
				};
				UiManager.Instance.OpenView(EUiViewName.BabelTowerSettlementView, param);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003CtraceId_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
			_003CtraceId_003E5__3 = null;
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
	private struct _003CRequestRankDataList_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerData data;

		public bool cacheMyRank;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Expected Obj, but got Unknown
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Invalid comparison between Unknown and I4
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					BabelTowerRankListRequest val = BabelTowerRankListRequest.Create();
					val.ActivityId = data.Id;
					val2 = Net.Instance.CallAsync((ERequestMessageId)22022, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRankDataList_003Ed__38>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BabelTowerRankListResponse val3 = (BabelTowerRankListResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode == 2500254)
					{
						data.SetRawSelfData(val3.SelfPassData);
						goto IL_00ee;
					}
					if ((int)val3.ErrorCode == 0)
					{
						data.SetRawFriendData(new List<PublicBabelTowerInfo>((IEnumerable<PublicBabelTowerInfo>)val3.FriendPassData));
						data.SetRawSelfData(val3.SelfPassData);
						goto IL_00ee;
					}
				}
				goto end_IL_0007;
				IL_00ee:
				if (cacheMyRank)
				{
					data.CacheAllOldRanks();
				}
				end_IL_0007:;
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
	private struct _003CSelectBabelActivityDeTermRequest_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int levelId;

		public List<int> deTermList;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					SelectBabelActivityDeTermRequest val = SelectBabelActivityDeTermRequest.Create();
					val.BabelTowerLevelId = levelId;
					val.BabelDeTermId.Add((IEnumerable<int>)deTermList);
					val2 = Net.Instance.CallAsync((ERequestMessageId)15583, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSelectBabelActivityDeTermRequest_003Ed__19>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SelectBabelActivityDeTermResponse val3 = (SelectBabelActivityDeTermResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 15540);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetShowNameRequestAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		public bool showName;

		public BabelTowerController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Expected Obj, but got Unknown
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerController babelTowerController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					BabelTowerShowNameRequest val = BabelTowerShowNameRequest.Create();
					val.ActivityId = activityId;
					val.ShowName = showName;
					val2 = Net.Instance.CallAsync((ERequestMessageId)19346, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSetShowNameRequestAsync_003Ed__40>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BabelTowerShowNameResponse val3 = (BabelTowerShowNameResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 27375);
					}
					else
					{
						babelTowerController.GetBabelTowerData().SetSelfShowName(showName);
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
	private struct _003CSubmitDeTermSelectionAndJump_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerController _003C_003E4__this;

		public int levelId;

		public List<int> deTermList;

		public bool jumpToPreBattle;

		public int currentStar;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerController babelTowerController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = babelTowerController.SelectBabelActivityDeTermRequest(levelId, deTermList).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSubmitDeTermSelectionAndJump_003Ed__20>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult() && jumpToPreBattle)
				{
					babelTowerController.OpenPreBattleView(levelId, currentStar);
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

	public int ActivityId;

	private static BabelTowerController? _Instance;

	public static BabelTowerController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityBabel";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new BabelTowerSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new BabelTowerData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)25196, (Action<IMessage, CallbackStatus>)BabelActivityLevelInfoNotify);
		Net.Instance.Register((ENotifyMessageId)27587, (Action<IMessage, CallbackStatus>)BabelActivityDeTermInfoNotify);
		Net.Instance.Register((ENotifyMessageId)29416, (Action<IMessage, CallbackStatus>)BabelActivityBuffInfoNotify);
		Net.Instance.Register((ENotifyMessageId)17704, (Action<IMessage, CallbackStatus>)BabelActivityTaskInfoNotify);
		Net.Instance.Register((ENotifyMessageId)26213, (Action<IMessage, CallbackStatus>)BabelActivityDailyTaskInfoNotify);
		Net.Instance.Register((ENotifyMessageId)24155, (Action<IMessage, CallbackStatus>)BabelActivitySettleInfoNotify);
		Net.Instance.Register((ENotifyMessageId)28583, (Action<IMessage, CallbackStatus>)BabelActivityInstInfoNotify);
		Net.Instance.Register((ENotifyMessageId)21097, (Action<IMessage, CallbackStatus>)BabelActivityItemNumUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25196);
		Net.Instance.UnRegister((ENotifyMessageId)27587);
		Net.Instance.UnRegister((ENotifyMessageId)29416);
		Net.Instance.UnRegister((ENotifyMessageId)17704);
		Net.Instance.UnRegister((ENotifyMessageId)26213);
		Net.Instance.UnRegister((ENotifyMessageId)24155);
		Net.Instance.UnRegister((ENotifyMessageId)28583);
		Net.Instance.UnRegister((ENotifyMessageId)21097);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
	}

	private void OnRoleChangeEnd()
	{
		if (ActivityId > 0)
		{
			GetBabelTowerData()?.UpdateAllLevelRoleIds();
		}
	}

	private void BabelActivityLevelInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BabelActivityLevelInfoNotify val = (BabelActivityLevelInfoNotify)msg;
		GetBabelTowerData().UpdateLevelInfosAndNotify((IEnumerable<BabelActivityLevelInfo>)val.BabelActivityLevelInfos);
		EventSystem.Instance.Emit(EEventName.BabelTowerRefreshLevelInfo);
	}

	private void BabelActivityDeTermInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		BabelActivityDeTermInfoNotify val = (BabelActivityDeTermInfoNotify)msg;
		BabelTowerData babelTowerData = GetBabelTowerData();
		foreach (BabelActivityDeTermInfo babelActivityDeTermInfo in val.BabelActivityDeTermInfos)
		{
			babelTowerData.DeTermUnlock[babelActivityDeTermInfo.DeTermId] = babelActivityDeTermInfo.DifficultUnlock;
		}
	}

	private void BabelActivityBuffInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		BabelActivityBuffInfoNotify val = (BabelActivityBuffInfoNotify)msg;
		BabelTowerData babelTowerData = GetBabelTowerData();
		foreach (BabelActivityBuffInfo babelActivityBuffInfo in val.BabelActivityBuffInfos)
		{
			babelTowerData.BuffUnlock[babelActivityBuffInfo.BabelBuffId] = babelActivityBuffInfo.DifficultUnlock;
		}
	}

	private void BabelActivityTaskInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		BabelActivityTaskInfoNotify val = (BabelActivityTaskInfoNotify)msg;
		BabelTowerData babelTowerData = GetBabelTowerData();
		foreach (ActivityTask activityTask in val.ActivityTasks)
		{
			babelTowerData.NormalQuest[activityTask.Id] = activityTask;
		}
		EventSystem.Instance.Emit(EEventName.BabelTowerRefreshQuestState);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, babelTowerData.Id);
	}

	private void BabelActivityDailyTaskInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		BabelActivityDailyTaskInfoNotify val = (BabelActivityDailyTaskInfoNotify)msg;
		BabelTowerData babelTowerData = GetBabelTowerData();
		foreach (ActivityTask activityTask in val.ActivityTasks)
		{
			babelTowerData.DailyQuest[activityTask.Id] = activityTask;
		}
		EventSystem.Instance.Emit(EEventName.BabelTowerRefreshQuestState);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, babelTowerData.Id);
	}

	private void BabelActivitySettleInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		BabelActivitySettleInfoNotify val = (BabelActivitySettleInfoNotify)msg;
		BabelTowerInstanceData instData = BabelTowerModel.Instance.CurrentChallengeInstData;
		if (instData == null)
		{
			return;
		}
		int levelId = instData.LevelId;
		int curStarNum = instData.CurStarNum;
		BabelTowerLevel levelConfig = ConfigBabelTowerLevelById.GetConfig(levelId, true).Value;
		int instId = levelConfig.InstId;
		int passStar = levelConfig.PassStar;
		bool flag = curStarNum >= passStar;
		bool isPass = val.IsPass;
		bool isDifficult = levelConfig.IsDifficult;
		if (isPass & flag)
		{
			UpdateLocalLevelDataOnPass(levelId, isDifficult, curStarNum, val);
		}
		if (isPass & isDifficult)
		{
			UniTaskExtensions.Forget(HandleHardLevelPassSettle(levelId, curStarNum, passStar, instId, instData, val));
			return;
		}
		IExploreRewardViewData exploreRewardViewData = null;
		int configId = (isPass ? 3025 : 3026);
		if (isPass)
		{
			string textKey = (flag ? "Text_BabelResultOverStarNum_Text" : "Text_BabelResultUnderStarNum_Text");
			string tipTextId = (flag ? "Text_BabelResultOverStarTip_Text1" : "Text_BabelResultUnderStarTip_Text");
			BabelTowerSuccessData babelTowerSuccessData = new BabelTowerSuccessData();
			babelTowerSuccessData.NewBabelBuffIds = new List<int>((IEnumerable<int>)val.NewBabelBuffIds);
			babelTowerSuccessData.NewBabelDeTermIds = new List<int>((IEnumerable<int>)val.NewBabelDeTermId);
			babelTowerSuccessData.StarTextParam = new TableTextArgNew(textKey, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { curStarNum, passStar }));
			babelTowerSuccessData.TipTextId = tipTextId;
			BabelTowerSuccessData babelTowerSuccessData2 = babelTowerSuccessData;
			exploreRewardViewData = new ExploreRewardViewData
			{
				ConfigId = configId,
				IsSuccess = true,
				BabelTowerSuccessData = babelTowerSuccessData2
			};
		}
		else
		{
			List<IRewardExploreBar> list = new List<IRewardExploreBar>();
			IReadOnlyList<TrainingData> trainingDataList = TrainingDegreeModel.Instance.GetTrainingDataList();
			if (trainingDataList != null)
			{
				foreach (TrainingData item3 in trainingDataList)
				{
					RewardExploreBar rewardExploreBar = new RewardExploreBar();
					rewardExploreBar.TrainingData = item3;
					list.Add(rewardExploreBar);
				}
			}
			exploreRewardViewData = new ExploreRewardViewData
			{
				ConfigId = configId,
				IsSuccess = false,
				ExploreBarDataList = list
			};
		}
		List<IRewardExploreConfirmButton> list2 = new List<IRewardExploreConfirmButton>();
		RewardExploreConfirmButtonData item = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Text_ButtonTextExit_Text",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = false,
			OnClickedCallback = ExitCallBack
		};
		list2.Add(item);
		if (!(val.IsPass & flag))
		{
			RewardExploreConfirmButtonData item2 = new RewardExploreConfirmButtonData
			{
				ButtonTextId = "Text_ChallengeAgain_Text",
				DescriptionTextId = null,
				IsTimeDownCloseView = false,
				IsClickedCloseView = false,
				OnClickedCallback = (int _) =>
				{
					//IL_0029: Unknown result type (might be due to invalid IL or missing references)
					//IL_002c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					//IL_006f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0074: Unknown result type (might be due to invalid IL or missing references)
					Nullable bottomToggleState = (UiManager.Instance.GetViewByName(EUiViewName.ExploreRewardView) as ExploreRewardView).GetBottomToggleState();
					if (bottomToggleState.HasValue && bottomToggleState == (Nullable)1)
					{
						int num = 0;
						List<int> deTermIdList = instData.DeTermIdList;
						if (deTermIdList != null)
						{
							foreach (int item4 in deTermIdList)
							{
								BabelTowerDeTerm babelTowerDeTerm = BabelTowerConfig.Instance.GetBabelTowerDeTerm(item4);
								num += babelTowerDeTerm.Star;
							}
						}
						BabelTowerLevelInfo param = new BabelTowerLevelInfo
						{
							BabelTowerLevelId = levelId,
							InstanceId = instId,
							RoleList = GetTeamRoleConfigIdListWithFill(),
							BuffList = (instData.BuffSelection ?? new List<int> { -1, -1 }),
							BuffCount = levelConfig.OptionalBabelBuffNum,
							StarNumber = num
						};
						UiManager.Instance.OpenView(EUiViewName.BabelTowerHardLevelInfoViewNew, param);
					}
					else
					{
						ReChallengeBabelTower();
					}
				}
			};
			list2.Add(item2);
			RewardExploreToggleData stateToggle = new RewardExploreToggleData
			{
				DescriptionTextId = "Text_ChangeFormation_Text"
			};
			((ExploreRewardViewData)exploreRewardViewData).StateToggle = stateToggle;
		}
		((ExploreRewardViewData)exploreRewardViewData).ButtonInfoList = list2;
		ItemRewardController.Instance.OpenExploreRewardViewNew(exploreRewardViewData);
		void ExitCallBack(int index)
		{
			if (isDifficult)
			{
				BabelTowerHardLevelChoseViewData param = new BabelTowerHardLevelChoseViewData
				{
					IfReturnToBabelTowerMainView = true,
					IfLeaveInstanceDungeonWhenMainViewClose = true
				};
				UiManager.Instance.OpenView(EUiViewName.BabelTowerHardLevelChoseView, param);
			}
			else
			{
				BabelTowerNormalLevelChoseViewData param2 = new BabelTowerNormalLevelChoseViewData
				{
					IfReturnToBabelTowerMainView = true,
					IfLeaveInstanceDungeonWhenMainViewClose = true
				};
				UiManager.Instance.OpenView(EUiViewName.BabelTowerNormalLevelChoseView, param2);
			}
		}
	}

	private void BabelActivityInstInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BabelActivityInstInfoNotify notify = (BabelActivityInstInfoNotify)msg;
		BabelTowerModel.Instance.UpdateCurrentChallengeInstDataByNotify(notify);
	}

	private void BabelActivityItemNumUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BabelActivityItemNumUpdateNotify val = (BabelActivityItemNumUpdateNotify)msg;
		GetBabelTowerData().CurrentItemCount = val.ActivityItemNum;
	}

	[AsyncStateMachine(typeof(_003CSelectBabelActivityDeTermRequest_003Ed__19))]
	public UniTask<bool> SelectBabelActivityDeTermRequest(int levelId, List<int> deTermList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectBabelActivityDeTermRequest_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.levelId = levelId;
		obj.deTermList = deTermList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectBabelActivityDeTermRequest_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSubmitDeTermSelectionAndJump_003Ed__20))]
	public UniTask SubmitDeTermSelectionAndJump(int levelId, List<int> deTermList, int currentStar, bool jumpToPreBattle = true, int quickId = -1)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CSubmitDeTermSelectionAndJump_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.levelId = levelId;
		obj.deTermList = deTermList;
		obj.currentStar = currentStar;
		obj.jumpToPreBattle = jumpToPreBattle;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSubmitDeTermSelectionAndJump_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenPreBattleView(int levelId, int currentStar)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(levelId);
		BabelTowerData babelTowerData = GetBabelTowerData();
		BabelActivityLevelInfo value = null;
		if (babelTowerLevelConfig.IsDifficult)
		{
			babelTowerData.HardLevelDataMap.TryGetValue(levelId, out value);
		}
		else
		{
			babelTowerData.NormalLevelDataMap.TryGetValue(levelId, out value);
		}
		List<int> list = new List<int>();
		RepeatedField<int> val;
		if (((value == null) ? ((int?)null) : value.MaxPassRoleSelection?.Count).GetValueOrDefault() > 0)
		{
			val = value.MaxPassRoleSelection;
		}
		else
		{
			val = ((value != null) ? value.RoleSelection : null);
		}
		if (val != null)
		{
			foreach (int item in val)
			{
				if (item > 0)
				{
					list.Add(item);
				}
			}
		}
		RemoveOutdatedMainRoleTrialIds(list);
		BabelTowerLevelInfo param = new BabelTowerLevelInfo
		{
			BabelTowerLevelId = levelId,
			InstanceId = babelTowerLevelConfig.InstId,
			RoleList = list,
			BuffList = ((((value != null) ? value.MaxPassBuffSelection : null) != null) ? new List<int>((IEnumerable<int>)value.MaxPassBuffSelection) : new List<int> { -1, -1 }),
			BuffCount = babelTowerLevelConfig.OptionalBabelBuffNum,
			StarNumber = currentStar
		};
		UiManager.Instance.OpenView(EUiViewName.BabelTowerHardLevelInfoViewNew, param);
	}

	public void RemoveOutdatedMainRoleTrialIds(List<int> roleList)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (roleList == null || roleList.Count == 0)
		{
			return;
		}
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		RoleModel instance = RoleModel.Instance;
		for (int i = 0; i < roleList.Count; i++)
		{
			int num = roleList[i];
			if (num <= 0)
			{
				continue;
			}
			if (num < 100000)
			{
				int num2 = instance.GetRoleDataById(num)?.GetRoleId() ?? 0;
				if (instance.IsMainRole(num2) && instance.GetRoleInstanceById(num2) == null)
				{
					roleList[i] = 0;
				}
				continue;
			}
			Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(num);
			if (!trialRoleConfig.HasValue)
			{
				continue;
			}
			int roleId = instance.GetRoleDataById(num)?.GetRoleId() ?? 0;
			if (instance.IsMainRole(roleId))
			{
				TrialRoleInfo value = trialRoleConfig.Value;
				if (value.Gender != (int)playerGender)
				{
					roleList[i] = 0;
				}
			}
		}
	}

	public void BabelTowerTaskRewardRequest(int taskId)
	{
		BabelTowerTaskRewardRequest val = BabelTowerTaskRewardRequest.Create();
		val.TaskId = taskId;
		Net.Instance.Call((ERequestMessageId)29737, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			BabelTowerTaskRewardResponse val2 = (BabelTowerTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27846);
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
				}
			}
		}), 0);
	}

	public void BabelTowerMultiTaskRewardRequest(List<int> taskIds)
	{
		if (taskIds.Count == 0)
		{
			return;
		}
		BabelTowerTaskRewardRequest val = BabelTowerTaskRewardRequest.Create();
		val.TaskIds.Add((IEnumerable<int>)taskIds);
		val.ActivityId = ActivityId;
		Net.Instance.Call((ERequestMessageId)29737, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			BabelTowerTaskRewardResponse val2 = (BabelTowerTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27846);
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
				}
			}
		}), 0);
	}

	public void BabelTowerDailyTaskRewardRequest(int taskId)
	{
		BabelTowerDailyTaskRewardRequest val = BabelTowerDailyTaskRewardRequest.Create();
		val.TaskId = taskId;
		Net.Instance.Call((ERequestMessageId)21019, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			BabelTowerDailyTaskRewardResponse val2 = (BabelTowerDailyTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29038);
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
				}
			}
		}), 0);
	}

	public void ResetBabelTowerLevelRequest(int levelId)
	{
		ResetBabelTowerLevelRequest val = ResetBabelTowerLevelRequest.Create();
		val.BabelTowerLevelId = levelId;
		Net.Instance.Call((ERequestMessageId)15515, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ResetBabelTowerLevelResponse val2 = (ResetBabelTowerLevelResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27304);
				}
				else
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("BabelTowerResetLevelTips");
					GetBabelTowerData().ClearMyRankData();
				}
			}
		}), 0);
	}

	public void BabelTowerSettlementRequest()
	{
		BabelTowerSettlementRequest val = BabelTowerSettlementRequest.Create();
		Net.Instance.Call((ERequestMessageId)24603, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			BabelTowerSettlementResponse val2 = (BabelTowerSettlementResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24082);
			}
		}), 0);
	}

	public void ReChallengeBabelTower()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerInstanceData currentChallengeInstData = BabelTowerModel.Instance.CurrentChallengeInstData;
		int levelId = currentChallengeInstData.LevelId;
		BabelTowerLevel value = ConfigBabelTowerLevelById.GetConfig(levelId, true).Value;
		int instId = value.InstId;
		List<int> teamRoleConfigIdListWithFill = GetTeamRoleConfigIdListWithFill();
		BabelTowerStartRequest(instId, teamRoleConfigIdListWithFill, levelId, currentChallengeInstData.BuffSelection ?? new List<int>(), BuildSkillBranchListFromRoleList(teamRoleConfigIdListWithFill));
	}

	public List<int> GetTeamRoleConfigIdListWithFill()
	{
		List<int> list = new List<int>(SceneTeamModel.Instance.GetTeamNormalRoleConfigIdList());
		for (int i = list.Count; i < 3; i++)
		{
			list.Add(0);
		}
		return list;
	}

	public List<int> BuildSkillBranchListFromRoleList(List<int> roleList)
	{
		RoleModel instance = RoleModel.Instance;
		List<int> list = new List<int>(roleList.Count);
		for (int i = 0; i < roleList.Count; i++)
		{
			int num = roleList[i];
			if (num <= 0)
			{
				list.Add(0);
			}
			else
			{
				list.Add(instance.GetRoleSkillBranchIdInGamePlay(num, ESkillBranchCacheType.BabelTower));
			}
		}
		return list;
	}

	public void BabelTowerStartRequest(int instanceId, List<int> roleList, int levelId, List<int> buffList, List<int> skillBranchList)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerData babelTowerData = GetBabelTowerData();
		UniTaskExtensions.Forget(RequestRankDataList(babelTowerData, cacheMyRank: true));
		BabelTowerCtx val = new BabelTowerCtx();
		val.LevelsId = levelId;
		val.SelectBuff.Add((IEnumerable<int>)buffList);
		val.SkillBranchId.Add((IEnumerable<int>)skillBranchList);
		InstanceDungeonModel.Instance.InstanceEnterContentText.BabelTowerCtx = val;
		int valueOrDefault = PlayerInfoModel.Instance.GetId().GetValueOrDefault();
		string traceId = $"{valueOrDefault}_{(long)Time.Instance.ServerTimeStamp}";
		BabelTowerModel.Instance.SetTraceId(traceId);
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(InstanceDungeonController.Instance.PrewarTeamFightRequest(instanceId, roleList), (Func<bool, UniTask>)((bool success) =>
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			if (success)
			{
				BabelTowerModel.Instance.CurrentSelectLevel = 0;
				ReportBabelTowerEnterSelection(BabelTowerModel.Instance.CurrentChallengeInstData?.TraceId ?? "", levelId, buffList);
			}
			return UniTask.CompletedTask;
		})));
	}

	public BabelTowerData GetBabelTowerData()
	{
		return (BabelTowerData)ActivityModel.Instance.GetActivityById(ActivityId);
	}

	public void OnClickInstanceDungeonExitButton()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (SceneTeamModel.Instance.GetCurrentGroupLivingState(playerId) != ETeamLivingState.Dead)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BabelTowerInstanceDungeonLeave);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap[1] = LeaveCallBack;
			confirmBoxDataNew.FunctionMap[2] = ReChallengeCallBack;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		static void LeaveCallBack()
		{
			BabelTowerMainViewData param = new BabelTowerMainViewData
			{
				IfLeaveInstanceDungeonWhenClose = true
			};
			UiManager.Instance.OpenView(EUiViewName.BabelTowerMainView, param);
		}
		void ReChallengeCallBack()
		{
			ReChallengeBabelTower();
		}
	}

	public void SaveNewLevelData(int levelId)
	{
		Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.BabelTowerNewLevel) ?? new Dictionary<int, bool>();
		dictionary[levelId] = true;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.BabelTowerNewLevel, dictionary);
	}

	public void SaveNewLevelClickData(int levelId, EBabelTowerDifficulty difficulty)
	{
		Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.BabelTowerNewLevelHasClick) ?? new Dictionary<int, bool>();
		dictionary[levelId] = true;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.BabelTowerNewLevelHasClick, dictionary);
		EventSystem.Instance.Emit(EEventName.BabelTowerLevelClick, levelId);
		EventSystem.Instance.Emit(EEventName.BabelTowerDifficultyLevelClick, (int)difficulty);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
	}

	private void UpdateLocalLevelDataOnPass(int levelId, bool isDifficult, int curStarNum, BabelActivitySettleInfoNotify response)
	{
		BabelTowerData babelTowerData = GetBabelTowerData();
		if (!(isDifficult ? babelTowerData.HardLevelDataMap : babelTowerData.NormalLevelDataMap).TryGetValue(levelId, out BabelActivityLevelInfo value))
		{
			return;
		}
		int passStar = value.PassStar;
		int maxPassUseTime = value.MaxPassUseTime;
		int useTime = response.UseTime;
		value.IsFinished = true;
		bool flag = curStarNum > passStar;
		bool flag2 = curStarNum == passStar;
		bool flag3 = maxPassUseTime == 0 || (flag2 && useTime > 0 && useTime < maxPassUseTime);
		bool flag4 = flag | flag3;
		if (flag)
		{
			value.PassStar = curStarNum;
		}
		if (flag3)
		{
			value.MaxPassUseTime = useTime;
		}
		if (flag4)
		{
			List<int> teamNormalRoleConfigIdList = SceneTeamModel.Instance.GetTeamNormalRoleConfigIdList();
			if (teamNormalRoleConfigIdList != null && teamNormalRoleConfigIdList.Count > 0)
			{
				value.MaxPassRoleSelection.Clear();
				value.MaxPassRoleSelection.Add((IEnumerable<int>)teamNormalRoleConfigIdList);
			}
			RepeatedField<int> newBabelBuffIds = response.NewBabelBuffIds;
			if (newBabelBuffIds.Count > 0)
			{
				value.MaxPassBuffSelection.Clear();
				value.MaxPassBuffSelection.Add((IEnumerable<int>)newBabelBuffIds);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CHandleHardLevelPassSettle_003Ed__37))]
	private UniTask HandleHardLevelPassSettle(int levelId, int curStarNum, int targetStarNum, int instId, BabelTowerInstanceData instData, BabelActivitySettleInfoNotify response)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleHardLevelPassSettle_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.levelId = levelId;
		obj.curStarNum = curStarNum;
		obj.targetStarNum = targetStarNum;
		obj.instId = instId;
		obj.instData = instData;
		obj.response = response;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleHardLevelPassSettle_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestRankDataList_003Ed__38))]
	public UniTask RequestRankDataList(BabelTowerData data, bool cacheMyRank = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRankDataList_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.data = data;
		obj.cacheMyRank = cacheMyRank;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRankDataList_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool ConvertProtoToRankData(PublicBabelTowerInfo protoData, BabelTowerRankItemData rankItemData, int levelId)
	{
		RepeatedField<PublicBabelTowerChallengeInfo> challengeInfo = protoData.ChallengeInfo;
		if (challengeInfo.Count == 0)
		{
			return false;
		}
		bool flag = levelId == -1;
		List<PublicBabelTowerChallengeInfo> list = new List<PublicBabelTowerChallengeInfo>();
		if (flag)
		{
			for (int i = 0; i < challengeInfo.Count; i++)
			{
				list.Add(challengeInfo[i]);
			}
		}
		else
		{
			for (int j = 0; j < challengeInfo.Count; j++)
			{
				PublicBabelTowerChallengeInfo val = challengeInfo[j];
				if (val.ChallengeId == levelId && val.UseTime > 0)
				{
					list.Add(val);
				}
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		int num = 0;
		int num2 = 0;
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		foreach (PublicBabelTowerChallengeInfo item in list)
		{
			num += item.Star;
			num2 += item.UseTime;
			foreach (BabelPassRoleInfo babelPassRoleInfo in item.BabelPassRoleInfos)
			{
				list2.Add(babelPassRoleInfo.RoleId);
				list3.Add(babelPassRoleInfo.RoleLevel);
			}
		}
		if (num2 <= 0)
		{
			return false;
		}
		rankItemData.Name = protoData.Name;
		rankItemData.ShowName = protoData.ShowName;
		rankItemData.HeadId = protoData.HeadId;
		rankItemData.TowerLevel = list[0].ChallengeId;
		rankItemData.PassStar = num;
		rankItemData.PassTime = num2;
		rankItemData.RoleIdList = list2;
		rankItemData.RoleLevelList = list3;
		rankItemData.HasData = true;
		rankItemData.TitleId = protoData.TitleId;
		rankItemData.TitleStarLevel = protoData.TitleExtraParam;
		rankItemData.PlayerId = protoData.PlayerId;
		rankItemData.ShowRoleList = !flag;
		return true;
	}

	[AsyncStateMachine(typeof(_003CSetShowNameRequestAsync_003Ed__40))]
	public UniTask SetShowNameRequestAsync(int activityId, bool showName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetShowNameRequestAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.activityId = activityId;
		obj.showName = showName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetShowNameRequestAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ReportBabelTowerRankChange(int levelId, int currentStar, int targetStar, int dungeonId, string traceId, int oldLevelRank, int newLevelRank, int oldTotalRank, int newTotalRank)
	{
		PublicBabelTowerInfo rawSelfData = GetBabelTowerData().GetRawSelfData();
		int i_best_star = currentStar;
		if (((rawSelfData != null) ? rawSelfData.ChallengeInfo : null) != null)
		{
			RepeatedField<PublicBabelTowerChallengeInfo> challengeInfo = rawSelfData.ChallengeInfo;
			for (int i = 0; i < challengeInfo.Count; i++)
			{
				if (challengeInfo[i].ChallengeId == levelId)
				{
					i_best_star = challengeInfo[i].Star;
					break;
				}
			}
		}
		BabelTowerRankChangeEvent babelTowerRankChangeEvent = new BabelTowerRankChangeEvent();
		babelTowerRankChangeEvent.i_best_star = i_best_star;
		babelTowerRankChangeEvent.i_current_star = currentStar;
		babelTowerRankChangeEvent.i_target_star = targetStar;
		babelTowerRankChangeEvent.i_dungeon_id = dungeonId;
		babelTowerRankChangeEvent.s_trace_id = traceId;
		babelTowerRankChangeEvent.s_battle_id = traceId;
		babelTowerRankChangeEvent.i_old_exp = oldLevelRank;
		babelTowerRankChangeEvent.i_new_exp = newLevelRank;
		babelTowerRankChangeEvent.i_old_level = oldTotalRank;
		babelTowerRankChangeEvent.i_new_level = newTotalRank;
		LogReportController.Instance.LogReport(babelTowerRankChangeEvent);
	}

	private static bool IsSameDeTermSet(List<int> a, int[] b)
	{
		if (a == null || b == null)
		{
			return false;
		}
		if (a.Count != b.Length)
		{
			return false;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item in a)
		{
			if (dictionary.TryGetValue(item, out var value))
			{
				dictionary[item] = value + 1;
			}
			else
			{
				dictionary[item] = 1;
			}
		}
		foreach (int key in b)
		{
			if (!dictionary.TryGetValue(key, out var value2) || value2 <= 0)
			{
				return false;
			}
			dictionary[key] = value2 - 1;
		}
		return true;
	}

	private void ReportBabelTowerEnterSelection(string traceId, int levelId, List<int> buffList)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerEnterSelectionLogEvent babelTowerEnterSelectionLogEvent = new BabelTowerEnterSelectionLogEvent();
		List<int> list = new List<int>();
		for (int i = 0; i < buffList.Count; i++)
		{
			if (buffList[i] > 0)
			{
				list.Add(buffList[i]);
			}
		}
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(levelId);
		int[] recommendBuffs = babelTowerLevelConfig.GetRecommendBuffArray() ?? Array.Empty<int>();
		bool s_buff_selection = list.Count > 0 && list.TrueForAll((int buffId) => Array.IndexOf(recommendBuffs, buffId) >= 0);
		babelTowerEnterSelectionLogEvent.s_buff_selection = s_buff_selection;
		List<BuffSelectionData> list2 = new List<BuffSelectionData>(list.Count);
		for (int num = 0; num < list.Count; num++)
		{
			list2.Add(new BuffSelectionData
			{
				i_buff_id = list[num]
			});
		}
		babelTowerEnterSelectionLogEvent.o_buff_selection = list2;
		List<int> allActiveDeTermList = BabelTowerModel.Instance.GetAllActiveDeTermList();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, IBabelTowerSelectInfo> item in BabelTowerModel.Instance.DeTermSelectInfo)
		{
			int key = item.Key;
			IBabelTowerSelectInfo value = item.Value;
			if (key != 0 && (value.State == EBabelTowerDeTermState.Select || value.State == EBabelTowerDeTermState.StaticSelect))
			{
				hashSet.Add(key);
			}
		}
		List<DeBuffSelectionData> list3 = new List<DeBuffSelectionData>(hashSet.Count);
		foreach (int item2 in hashSet)
		{
			list3.Add(new DeBuffSelectionData
			{
				i_debuff_id = item2
			});
		}
		babelTowerEnterSelectionLogEvent.o_debuff_selection = list3;
		int currentQuickIndex = BabelTowerModel.Instance.CurrentQuickIndex;
		string s_debuff_selection = "非预设";
		if (currentQuickIndex >= 0)
		{
			IReadOnlyList<BabelTowerQuick> babelTowerQuickByInstId = BabelTowerConfig.Instance.GetBabelTowerQuickByInstId(babelTowerLevelConfig.InstId);
			if (babelTowerQuickByInstId != null && currentQuickIndex < babelTowerQuickByInstId.Count)
			{
				BabelTowerQuick val = babelTowerQuickByInstId[currentQuickIndex];
				if (IsSameDeTermSet(allActiveDeTermList, val.GetBuffGroupArray()))
				{
					s_debuff_selection = val.DifficultyTextKey;
				}
			}
		}
		babelTowerEnterSelectionLogEvent.s_debuff_selection = s_debuff_selection;
		babelTowerEnterSelectionLogEvent.s_trace_id = traceId;
		babelTowerEnterSelectionLogEvent.s_battle_id = traceId;
		LogReportController.Instance.LogReport(babelTowerEnterSelectionLogEvent);
	}

	public static BabelTowerController GetOrCreateInstance()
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
		_Instance = new BabelTowerController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BabelTowerController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
