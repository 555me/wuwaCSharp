using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

[Controller(0)]
public class AdamSmasherController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterAdamSmasherDungeon_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int instId;

		public AdamSmasherController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdamSmasherController adamSmasherController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = InstanceDungeonController.Instance.PrewarTeamFightRequest(instId, adamSmasherController.SelectedRoleIdList).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterAdamSmasherDungeon_003Ed__19>(ref val, ref this);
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
	private struct _003COpenAdamSmasherSelectView_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.AdamSmasherSelectView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenAdamSmasherSelectView_003Ed__13>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				result = true;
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
	private struct _003CReChallenge_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = InstanceDungeonEntranceController.Instance.RestartInstanceDungeon().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CReChallenge_003Ed__17>(ref val, ref this);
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
	private struct _003CRequestStartChallenge_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int stageId;

		public List<int> roleIdList;

		public AdamSmasherController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdamSmasherController adamSmasherController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0222;
				}
				if (stageId <= 0)
				{
					Log.Instance.Warn((ELogModule)199, (ELogAuthor)100, "[AdamSmasher] 未选择关卡", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else if (roleIdList.Count == 0)
				{
					Log.Instance.Warn((ELogModule)199, (ELogAuthor)100, "[AdamSmasher] 编队为空", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					Nullable val2 = CyberPunkConfig.Instance?.GetStageConfig(stageId);
					if (val2.HasValue)
					{
						adamSmasherController.SelectedRoleIdList = new List<int>(roleIdList);
						Log.Instance.Info((ELogModule)199, (ELogAuthor)100, $"{"[AdamSmasher]"} 提交编队 stageId={stageId} roles=[{string.Join(",", roleIdList)}]", default(ReadOnlySpan<(string, object)>));
						InstanceDungeonModel.Instance.ClearInstanceEnterContentText();
						EdgeRunnerLordGymCtx val3 = EdgeRunnerLordGymCtx.Create();
						val3.LordGymId = stageId;
						InstanceDungeonModel.Instance.InstanceEnterContentText.EdgeRunnerLordGymCtx = val3;
						EdgeRunnerLordGym value = val2.Value;
						val = adamSmasherController.EnterAdamSmasherDungeon(value.InstId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestStartChallenge_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_0222;
					}
					Log.Instance.Error((ELogModule)199, (ELogAuthor)100, $"{"[AdamSmasher]"} 关卡配置不存在 stageId={stageId}", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				goto end_IL_000e;
				IL_0222:
				result = val.GetResult();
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

	private const string LOG_TAG = "[AdamSmasher]";

	private const int ADAM_SMASHER_ACTIVITY_UID = 0;

	private const int SECONDS_PER_MINUTE = 60;

	private List<int> SelectedRoleIdList = new List<int>();

	private static AdamSmasherController? _Instance;

	public static AdamSmasherController Instance => _Instance;

	protected override bool OnInit()
	{
		OnRegisterNetEvent();
		OnAddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		OnUnRegisterNetEvent();
		OnRemoveEvents();
		ResetAllState();
		return true;
	}

	private void ResetAllState()
	{
		SelectedRoleIdList.Clear();
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)24470, (Action<IMessage, CallbackStatus>)OnAdamSmasherResultNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24470);
	}

	protected void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
	}

	protected void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
	}

	private void OnAdamSmasherResultNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		EdgeRunnerLordGymLevelPlayResultNotify val = (EdgeRunnerLordGymLevelPlayResultNotify)msg;
		if (IsCyberPunkActivityEnded())
		{
			OpenActivityEndedFailView(val);
			return;
		}
		EdgeRunnerLordGymPassRecord lordGymPassRecord = val.LordGymPassRecord;
		if (!val.IsSuccess)
		{
			int failLoadGymId = val.FailLoadGymId;
			AdamSmasherChallengeFailViewParam param = new AdamSmasherChallengeFailViewParam
			{
				StageId = failLoadGymId
			};
			UiManager.Instance.OpenView(EUiViewName.AdamSmasherChallengeFailView, param);
		}
		else
		{
			if (lordGymPassRecord == null)
			{
				return;
			}
			CyberPunkData cyberPunkData = GetCyberPunkData();
			if (cyberPunkData == null)
			{
				return;
			}
			cyberPunkData.UpdateAdamSmasherPassRecord(lordGymPassRecord);
			List<RewardItemData> list = new List<RewardItemData>();
			foreach (ItemData itemData in val.ItemDatas)
			{
				RewardItemData item = new RewardItemData(itemData.ItemId, itemData.Count, (itemData.ItemIncId != 0) ? new int?(itemData.ItemIncId) : ((int?)null));
				list.Add(item);
			}
			List<IRewardExploreConfirmButton> list2 = null;
			RewardExploreConfirmButtonData item2 = new RewardExploreConfirmButtonData
			{
				ButtonTextId = "ConfirmBox_505_ButtonText_0",
				DescriptionTextId = null,
				IsTimeDownCloseView = false,
				IsClickedCloseView = true,
				OnClickedCallback = (int num) =>
				{
					UiManager.Instance.OpenView(EUiViewName.AdamSmasherSelectView);
				}
			};
			int nextStageId = GetNextStageId(lordGymPassRecord.LoadGymId);
			if (nextStageId > 0 && IsStageUnlocked(nextStageId))
			{
				RewardExploreConfirmButtonData item3 = new RewardExploreConfirmButtonData
				{
					ButtonTextId = "Text_GymContinueChallenge_Text",
					DescriptionTextId = null,
					IsTimeDownCloseView = false,
					IsClickedCloseView = true,
					OnClickedCallback = (int num) =>
					{
						//IL_001c: Unknown result type (might be due to invalid IL or missing references)
						UniTaskExtensions.Forget<bool>(RequestStartChallenge(nextStageId, new List<int>(SelectedRoleIdList)));
					}
				};
				list2 = new List<IRewardExploreConfirmButton> { item2, item3 };
			}
			else
			{
				RewardExploreConfirmButtonData item4 = new RewardExploreConfirmButtonData
				{
					ButtonTextId = "Text_GymReturnToWorld_Text",
					DescriptionTextId = null,
					IsTimeDownCloseView = false,
					IsClickedCloseView = true,
					OnClickedCallback = (int num) =>
					{
						//IL_0005: Unknown result type (might be due to invalid IL or missing references)
						UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
					}
				};
				list2 = new List<IRewardExploreConfirmButton> { item2, item4 };
			}
			RewardExploreRecordData exploreRecordInfo = new RewardExploreRecordData
			{
				TitleTextId = "LordGym_TimeTitle",
				Record = TimeUtil.Instance.GetTimeString(val.PassTime),
				IsNewRecord = val.IsNewRecord
			};
			ExploreRewardViewData data = new ExploreRewardViewData
			{
				ConfigId = 3011,
				IsSuccess = true,
				RewardItemDataList = list,
				ExploreRecordInfo = exploreRecordInfo,
				ButtonInfoList = list2,
				IsBagFull = val.IsPkgFull
			};
			ItemRewardController.Instance.OpenExploreRewardViewNew(data);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, 0);
		}
	}

	private void OnWorldDoneAndCloseLoading()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			return;
		}
		foreach (int currentActivityId2 in ActivityRoleTrialController.Instance.CurrentActivityIdList)
		{
			if (!(ActivityModel.Instance.GetActivityById(currentActivityId2) is ActivityRoleTrialData activityRoleTrialData) || !activityRoleTrialData.IsRoleInstanceOn())
			{
				continue;
			}
			int currentActivityId = CyberPunkController.Instance.CurrentActivityId;
			IReadOnlyList<EdgeRunnerTrial> readOnlyList = CyberPunkConfig.Instance?.GetTrialRoleListByCyberPunkActivityId(currentActivityId) ?? Array.Empty<EdgeRunnerTrial>();
			bool flag = false;
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				EdgeRunnerTrial val = readOnlyList[i];
				if (val.ActivityId == currentActivityId2)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			activityRoleTrialData.SetRoleTrialState(ERoleTrialFlowState.ActivityOn);
			if (GetCyberPunkData() == null)
			{
				break;
			}
			ActivityController.Instance.OpenActivityById(currentActivityId, EActivityViewOpenType.Other, null, (bool _) =>
			{
				if (GetCyberPunkData() != null)
				{
					UiManager.Instance.OpenView(EUiViewName.CyberPunkTrialRoleView);
				}
			});
			break;
		}
	}

	[AsyncStateMachine(typeof(_003COpenAdamSmasherSelectView_003Ed__13))]
	public UniTask<bool> OpenAdamSmasherSelectView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenAdamSmasherSelectView_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenAdamSmasherSelectView_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool IsStageUnlocked(int stageId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<EdgeRunnerLordGym> stageConfigList = GetStageConfigList();
		if (stageConfigList == null || stageConfigList.Count == 0)
		{
			return false;
		}
		EdgeRunnerLordGym val = stageConfigList[0];
		if (val.Id == stageId)
		{
			return true;
		}
		GetCyberPunkData();
		return IsStageCleared(stageId - 1);
	}

	public bool IsStageCleared(int stageId)
	{
		EdgeRunnerLordGymPassRecord val = GetCyberPunkData()?.GetAdamSmasherData(stageId);
		if (val != null)
		{
			return val.PassTime > 0;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CRequestStartChallenge_003Ed__16))]
	public UniTask<bool> RequestStartChallenge(int stageId, List<int> roleIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestStartChallenge_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.stageId = stageId;
		obj.roleIdList = roleIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestStartChallenge_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CReChallenge_003Ed__17))]
	public UniTask<bool> ReChallenge(int stageId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CReChallenge_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReChallenge_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public IReadOnlyList<int> GetSelectedRoleIdList()
	{
		return SelectedRoleIdList;
	}

	[AsyncStateMachine(typeof(_003CEnterAdamSmasherDungeon_003Ed__19))]
	public UniTask<bool> EnterAdamSmasherDungeon(int instId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterAdamSmasherDungeon_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.instId = instId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterAdamSmasherDungeon_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public AdamStageDetailInfo? GetStageDetailInfo(int stageId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = CyberPunkConfig.Instance?.GetStageConfig(stageId);
		if (!val.HasValue)
		{
			return null;
		}
		EdgeRunnerLordGymPassRecord val2 = GetCyberPunkData()?.GetAdamSmasherData(stageId);
		AdamStageDetailInfo adamStageDetailInfo = new AdamStageDetailInfo();
		EdgeRunnerLordGym value = val.Value;
		adamStageDetailInfo.RecommendLevel = value.Level;
		value = val.Value;
		adamStageDetailInfo.BuffDesc = value.BuffDesc ?? "";
		adamStageDetailInfo.BestScore = 0;
		adamStageDetailInfo.BestTime = ((val2 != null) ? val2.PassTime : 0);
		value = val.Value;
		adamStageDetailInfo.HasFirstClearReward = value.RewardId > 0;
		adamStageDetailInfo.FirstClearRewardClaimed = val2 != null;
		return adamStageDetailInfo;
	}

	public List<TItem> GetSelectedStageRewardPreview(int stageId)
	{
		int num = CyberPunkConfig.Instance?.GetFirstRewardPreview(stageId) ?? 0;
		if (num <= 0)
		{
			return new List<TItem>();
		}
		List<TItem> exchangeRewardPreviewRewardList = ExchangeRewardConfig.Instance.GetExchangeRewardPreviewRewardList(num);
		if (exchangeRewardPreviewRewardList == null)
		{
			return new List<TItem>();
		}
		return exchangeRewardPreviewRewardList;
	}

	public string? GetStageRecordText(int stageId)
	{
		EdgeRunnerLordGymPassRecord val = GetCyberPunkData()?.GetAdamSmasherData(stageId);
		if (val == null || val.PassTime <= 0)
		{
			return null;
		}
		int num = val.PassTime / 60;
		int num2 = val.PassTime % 60;
		return num.ToString("D2") + ":" + num2.ToString("D2");
	}

	public int[] GetTrialRoleIds(int stageId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = CyberPunkConfig.Instance?.GetStageConfig(stageId);
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			EdgeRunnerLordGym valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.GetTrialRoleArray();
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		return (int[])obj;
	}

	public int[] GetUpRoleIds(int stageId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = CyberPunkConfig.Instance?.GetStageConfig(stageId);
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			EdgeRunnerLordGym valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.GetUpRoleArray();
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		return (int[])obj;
	}

	public bool IsInAdamSmasherDungeon()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = GameModeModel.Instance?.InstanceDungeon;
		if (!val.HasValue)
		{
			return false;
		}
		InstanceDungeon value = val.Value;
		return value.InstSubType == 56;
	}

	private bool IsCyberPunkActivityEnded()
	{
		int currentActivityId = CyberPunkController.Instance.CurrentActivityId;
		if (currentActivityId <= 0)
		{
			return false;
		}
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(currentActivityId);
		if (activityById == null)
		{
			return true;
		}
		return !activityById.CheckIfInOpenTime();
	}

	private void OpenActivityEndedFailView(EdgeRunnerLordGymLevelPlayResultNotify notify)
	{
		int num;
		if (notify.FailLoadGymId == 0)
		{
			EdgeRunnerLordGymPassRecord lordGymPassRecord = notify.LordGymPassRecord;
			num = ((lordGymPassRecord != null) ? lordGymPassRecord.LoadGymId : 0);
		}
		else
		{
			num = notify.FailLoadGymId;
		}
		int stageId = num;
		AdamSmasherChallengeFailViewParam param = new AdamSmasherChallengeFailViewParam
		{
			StageId = stageId,
			IsActivityEnded = true
		};
		UiManager.Instance.OpenView(EUiViewName.AdamSmasherChallengeFailView, param);
	}

	private CyberPunkData? GetCyberPunkData()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)100);
		if (currentActivitiesByType != null && currentActivitiesByType.Count > 0)
		{
			return currentActivitiesByType[0] as CyberPunkData;
		}
		return null;
	}

	private IReadOnlyList<EdgeRunnerLordGym>? GetStageConfigList()
	{
		int currentActivityId = CyberPunkController.Instance.CurrentActivityId;
		return CyberPunkConfig.Instance?.GetStageConfigList(currentActivityId);
	}

	private int GetNextStageId(int stageId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<EdgeRunnerLordGym> stageConfigList = GetStageConfigList();
		if (stageConfigList == null || stageConfigList.Count == 0)
		{
			return 0;
		}
		int num = -1;
		EdgeRunnerLordGym val;
		for (int i = 0; i < stageConfigList.Count; i++)
		{
			val = stageConfigList[i];
			if (val.Id == stageId)
			{
				num = i;
				break;
			}
		}
		if (num < 0 || num >= stageConfigList.Count - 1)
		{
			return 0;
		}
		val = stageConfigList[num + 1];
		return val.Id;
	}

	public static AdamSmasherController GetOrCreateInstance()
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
		_Instance = new AdamSmasherController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AdamSmasherController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
