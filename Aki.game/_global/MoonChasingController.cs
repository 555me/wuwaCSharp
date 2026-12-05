using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

public class MoonChasingController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenMainView_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MoonChasingMainViewModel data;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					int num2 = 0;
					num2 = (UiManager.Instance.IsViewOpen(EUiViewName.RecallFunctionView) ? 1 : ((!UiManager.Instance.IsViewOpen(EUiViewName.PhantomExploreView)) ? 3 : 2));
					int instanceId = InstanceDungeonModel.Instance.GetInstanceId();
					MoonChasingSource logData = new MoonChasingSource
					{
						i_open_way = num2,
						i_inst_id = instanceId
					};
					LogReportController.Instance.LogReport(logData);
					val = UiManager.Instance.OpenViewAsync(EUiViewName.MoonChasingMainView, data).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenMainView_003Ed__0>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				hasValue = val.GetResult().HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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
	private struct _003CTrackMoonAllDataRequest_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoonChasingController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoonChasingController moonChasingController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						moonChasingController.TrackMoonBuildingDataRequest(),
						moonChasingController.TrackMoonEntrustDataRequest(),
						moonChasingController.TrackMoonRoleDataRequest()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTrackMoonAllDataRequest_003Ed__28>(ref val2, ref this);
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
	private struct _003CTrackMoonBuildingDataRequest_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TrackMoonBuildingDataRequest val = TrackMoonBuildingDataRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)26292, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CTrackMoonBuildingDataRequest_003Ed__30>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrackMoonBuildingDataResponse val3 = (TrackMoonBuildingDataResponse)val2.GetResult();
				if (val3 != null)
				{
					MoonChasingBuildingModel.Instance.SetAllBuildingData((IReadOnlyList<BuildingInfo>)val3.BuildingInfos);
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
	private struct _003CTrackMoonEntrustDataRequest_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TrackMoonEntrustDataRequest val = TrackMoonEntrustDataRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)28535, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CTrackMoonEntrustDataRequest_003Ed__29>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrackMoonEntrustDataResponse val3 = (TrackMoonEntrustDataResponse)val2.GetResult();
				if (val3 != null)
				{
					MoonChasingBusinessModel.Instance.SetAllDelegationData((IReadOnlyList<EntrustInfo>)val3.EntrustInfos);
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
	private struct _003CTrackMoonMemoryInfoRequest_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<IMemoryItemData>> _003C_003Et__builder;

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
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			List<IMemoryItemData> result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TrackMoonSettleRequest val = TrackMoonSettleRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)15206, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CTrackMoonMemoryInfoRequest_003Ed__41>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrackMoonSettleResponse val3 = (TrackMoonSettleResponse)val2.GetResult();
				if (val3 == null)
				{
					result = new List<IMemoryItemData>();
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 27600);
					result = new List<IMemoryItemData>();
				}
				else
				{
					result = MoonChasingModel.Instance.GetMemoryInfo(val3);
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
	private struct _003CTrackMoonRoleDataRequest_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TrackMoonRoleDataRequest val = TrackMoonRoleDataRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)20217, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CTrackMoonRoleDataRequest_003Ed__31>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrackMoonRoleDataResponse val3 = (TrackMoonRoleDataResponse)val2.GetResult();
				if (val3 != null)
				{
					MoonChasingBusinessModel.Instance.SetAllEditTeamData((IReadOnlyList<EntrustRoleInfo>)val3.EntrustRoleInfos);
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

	private static MoonChasingController? _Instance;

	public static MoonChasingController Instance => _Instance;

	[AsyncStateMachine(typeof(_003COpenMainView_003Ed__0))]
	public UniTask<bool> OpenMainView(MoonChasingMainViewModel data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenMainView_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenMainView_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenBusinessMainView()
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.BusinessMainView))
		{
			if (UiManager.Instance.GetViewByName(EUiViewName.BusinessMainView) != null)
			{
				UiManager.Instance.NormalResetToView(EUiViewName.BusinessMainView);
				return;
			}
			MoonChasingBusinessViewModel param = new MoonChasingBusinessViewModel();
			UiManager.Instance.OpenView(EUiViewName.BusinessMainView, param);
		}
	}

	public void OpenRewardView(bool canAccomplishTask = true)
	{
		UiManager.Instance.OpenView(EUiViewName.RewardMainView, canAccomplishTask);
	}

	public void OpenTaskView(EMoonChasingTaskType taskType = EMoonChasingTaskType.MainLine, int taskId = 0, bool isLastTask = false)
	{
		MoonChasingTaskViewData param = new MoonChasingTaskViewData(taskType, taskId, isLastTask);
		UiManager.Instance.OpenView(EUiViewName.MoonChasingTaskView, param);
	}

	public void OpenTipsTravelView(IBusinessTipsTravelData data)
	{
		EventSystem.Instance.Emit(EEventName.OpenTipsTravelView);
		UiManager.Instance.OpenView(EUiViewName.BusinessTipsTravelView, data);
	}

	public void OpenTipsShopView(IBusinessTipsShopData data)
	{
		EventSystem.Instance.Emit(EEventName.OpenTipsShopView);
		UiManager.Instance.OpenView(EUiViewName.BusinessTipsShopView, data);
	}

	public void TipsTravelSkipToNextStep()
	{
		if (MoonChasingBusinessModel.Instance.GetResultData().IsTriggerEvent)
		{
			UiManager.Instance.CloseView(EUiViewName.BusinessTipsTravelView);
			UiManager.Instance.OpenView(EUiViewName.BusinessTipsBurstView);
		}
		else
		{
			UiManager.Instance.CloseView(EUiViewName.BusinessTipsTravelView);
			UiManager.Instance.OpenView(EUiViewName.BusinessTipsFinishView);
		}
	}

	public void OpenResultView()
	{
		UiManager.Instance.CloseView(EUiViewName.BusinessTipsBurstView);
		UiManager.Instance.OpenView(EUiViewName.BusinessTipsResultView);
	}

	public void OpenTipsFinishView()
	{
		UiManager.Instance.CloseView(EUiViewName.BusinessTipsResultView);
		UiManager.Instance.OpenView(EUiViewName.BusinessTipsFinishView);
	}

	public void OpenTipsPopularityUpView(MoonChasingPopularityUpData popularityUpData)
	{
		UiManager.Instance.CloseView(EUiViewName.BusinessTipsFinishView);
		UiManager.Instance.OpenView(EUiViewName.BusinessTipsPopularityUpView, popularityUpData);
	}

	public void OpenHelperView()
	{
		UiManager.Instance.OpenView(EUiViewName.BusinessHelperView);
	}

	public void OpenHandbookView()
	{
		UiManager.Instance.OpenView(EUiViewName.MoonChasingHandbookView);
	}

	public void OpenMemoryEntranceView()
	{
		UiManager.Instance.OpenView(EUiViewName.MoonChasingMemoryView);
	}

	public void OpenBuildingTipsInfoView(int buildingId)
	{
		BuildingTipsInfoViewModel buildingTipsInfoViewModel = new BuildingTipsInfoViewModel();
		buildingTipsInfoViewModel.BuildingId = buildingId;
		UiManager.Instance.OpenView(EUiViewName.BuildingTipsInfoView, buildingTipsInfoViewModel);
	}

	public void OpenBuildingLevelUpView(bool isLevelUp, int buildingId)
	{
		BuildingLevelUpViewModel buildingLevelUpViewModel = new BuildingLevelUpViewModel();
		buildingLevelUpViewModel.IsLevelUp = isLevelUp;
		buildingLevelUpViewModel.BuildingId = buildingId;
		UiManager.Instance.OpenView(EUiViewName.BuildingLevelUpView, buildingLevelUpViewModel);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.ConditionUnlockRole, (Action)OnShowUnlockRoleView);
		EventSystem.Instance.Add(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
		EventSystem.Instance.Add(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
		EventSystem.Instance.Add(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(PlotNetworkEnd));
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.ConditionUnlockRole, (Action)OnShowUnlockRoleView);
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
		EventSystem.Instance.Remove(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(PlotNetworkEnd));
	}

	private void OnShowUnlockRoleView()
	{
		if (!MoonChasingBusinessModel.Instance.IsInDelegate && !MoonChasingBusinessModel.Instance.IsUnlockRoleIdEmpty())
		{
			UiManager.Instance.OpenView(EUiViewName.MoonChasingUnlockRoleView);
		}
	}

	private void OnQuestStateChange(int id, QuestState status, EQuestStatusUpdateReason reason)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (MoonChasingModel.Instance.MainQuestIdList.Contains(id))
		{
			flag = true;
		}
		if (!flag && MoonChasingModel.Instance.BranchQuestIdList.Contains(id))
		{
			flag = true;
		}
		if (flag && (int)QuestNewModel.Instance.GetQuestState(id) != 0)
		{
			EventSystem.Instance.Emit(EEventName.MoonChasingRefreshQuestRedDot);
		}
	}

	private void PlotNetworkEnd(PlotResultInfo plotResult)
	{
		if (MoonChasingBuildingModel.Instance.CheckPlotInfoValid(plotResult))
		{
			MoonChasingPopularityUpData popularityUpData = MoonChasingBuildingModel.Instance.GetPopularityUpData();
			if (popularityUpData != null)
			{
				UiManager.Instance.OpenView(EUiViewName.BusinessTipsPopularityUpView, popularityUpData);
				MoonChasingBuildingModel.Instance.SetPopularityUpData(null);
			}
		}
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)23338, (Action<IMessage, CallbackStatus>)OnTrackMoonConditionNotify);
		Net.Instance.Register((ENotifyMessageId)20094, (Action<IMessage, CallbackStatus>)OnTrackMoonTargetUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)28408, (Action<IMessage, CallbackStatus>)OnTrackMoonIllustratedNotify);
		Net.Instance.Register((ENotifyMessageId)27561, (Action<IMessage, CallbackStatus>)OnTrackMoonRolePropChangeNotify);
		Net.Instance.Register((ENotifyMessageId)19882, (Action<IMessage, CallbackStatus>)OnTrackMoonTokenCoinNotify);
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		int wishItemId = BusinessConfig.Instance.GetWishItemId();
		if (configId == wishItemId)
		{
			EventSystem.Instance.Emit(EEventName.MoonChasingRefreshRoleRedDot);
			return;
		}
		int tokenItemId = BusinessConfig.Instance.GetTokenItemId();
		if (configId == tokenItemId)
		{
			EventSystem.Instance.Emit(EEventName.MoonChasingRefreshRewardRedDot);
			return;
		}
		int coinItemId = BusinessConfig.Instance.GetCoinItemId();
		if (configId == coinItemId)
		{
			EventSystem.Instance.Emit(EEventName.MoonChasingRefreshBuildingRedDot);
		}
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)23338);
		Net.Instance.UnRegister((ENotifyMessageId)20094);
		Net.Instance.UnRegister((ENotifyMessageId)28408);
		Net.Instance.UnRegister((ENotifyMessageId)27561);
		Net.Instance.UnRegister((ENotifyMessageId)19882);
	}

	private void OnTrackMoonConditionNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		TrackMoonConditionNotify val = (TrackMoonConditionNotify)msg;
		if ((int)val.TrackMoonConditionType == 0)
		{
			MoonChasingBusinessModel.Instance.ConditionUnlockDelegationData(val.TrackMoonUpdateInfo.EntrustInfo);
		}
		else if ((int)val.TrackMoonConditionType == 1)
		{
			MoonChasingBusinessModel.Instance.ConditionUnlockEditTeamData(val.TrackMoonUpdateInfo.EntrustRoleInfo);
		}
		else if ((int)val.TrackMoonConditionType == 2)
		{
			MoonChasingBuildingModel.Instance.ConditionUnlockBuildingData(val.TrackMoonUpdateInfo.BuildingInfo);
		}
	}

	private void OnTrackMoonTargetUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TrackMoonTargetUpdateNotify val = (TrackMoonTargetUpdateNotify)msg;
		MoonChasingRewardModel.Instance.SetAllRewardTargetData((IEnumerable<TrackMoonTarget>)val.TrackMoonTargets);
	}

	private void OnTrackMoonIllustratedNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (int id in ((TrackMoonIllustratedNotify)msg).Ids)
		{
			HandbookRewardData handbookRewardDataById = MoonChasingModel.Instance.GetHandbookRewardDataById(id);
			if (handbookRewardDataById != null)
			{
				handbookRewardDataById.Achieved = true;
			}
		}
		EventSystem.Instance.Emit(EEventName.TrackMoonHandbookUpdate);
	}

	private void OnTrackMoonRolePropChangeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (EntrustRoleInfo roleProp in ((TrackMoonRolePropChangeNotify)msg).RoleProps)
		{
			MoonChasingBusinessModel.Instance.SetEditTeamData(roleProp);
		}
	}

	private void OnTrackMoonTokenCoinNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TrackMoonTokenCoinNotify val = (TrackMoonTokenCoinNotify)msg;
		MoonChasingRewardModel.Instance.TargetGetCount = val.TokenCoin;
	}

	[AsyncStateMachine(typeof(_003CTrackMoonAllDataRequest_003Ed__28))]
	public UniTask TrackMoonAllDataRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTrackMoonAllDataRequest_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrackMoonAllDataRequest_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTrackMoonEntrustDataRequest_003Ed__29))]
	private UniTask TrackMoonEntrustDataRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CTrackMoonEntrustDataRequest_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrackMoonEntrustDataRequest_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTrackMoonBuildingDataRequest_003Ed__30))]
	private UniTask TrackMoonBuildingDataRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CTrackMoonBuildingDataRequest_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrackMoonBuildingDataRequest_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTrackMoonRoleDataRequest_003Ed__31))]
	private UniTask TrackMoonRoleDataRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CTrackMoonRoleDataRequest_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrackMoonRoleDataRequest_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void BuildingLevelUpRequest(int id)
	{
		BuildingLevelUpRequest val = BuildingLevelUpRequest.Create();
		val.BuildingId = id;
		int lastPopularity = MoonChasingModel.Instance.GetPopularityValue();
		Net.Instance.Call((ERequestMessageId)22480, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			BuildingLevelUpResponse val2 = (BuildingLevelUpResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26925);
				}
				else
				{
					MoonChasingBuildingModel.Instance.LevelUpBuildingData(val2.BuildingInfo, lastPopularity, val2.PeopleLike);
					OpenBuildingLevelUpView(isLevelUp: true, id);
				}
			}
		}), 0);
	}

	public void BuildingUnLockRequest(int id)
	{
		BuildingUnLockRequest val = BuildingUnLockRequest.Create();
		val.BuildingId = id;
		int lastPopularity = MoonChasingModel.Instance.GetPopularityValue();
		Net.Instance.Call((ERequestMessageId)26985, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			BuildingUnLockResponse val2 = (BuildingUnLockResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28422);
				}
				else
				{
					MoonChasingBuildingModel.Instance.UnlockBuildingData(id, lastPopularity, val2.PeopleLike);
					OpenBuildingLevelUpView(isLevelUp: false, id);
				}
			}
		}), 0);
	}

	public void BuildingBuildFlowRequest(int id, Action<bool> callback)
	{
		TrackMoonBuildFlowRequest val = TrackMoonBuildFlowRequest.Create();
		val.BuildingId = id;
		Net.Instance.Call((ERequestMessageId)21892, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			TrackMoonBuildFlowResponse val2 = (TrackMoonBuildFlowResponse)msg;
			if (val2 != null)
			{
				bool obj = true;
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28422);
					obj = false;
				}
				callback(obj);
			}
		}), 0);
	}

	public void AcceptDelegateRequest(int delegateId, List<int> roleIdList)
	{
		MoonChasingBusinessModel.Instance.SetIsInDelegate(value: true);
		AcceptEntrustRequest val = AcceptEntrustRequest.Create();
		val.EntrustId = delegateId;
		val.RoleIds.Add((IEnumerable<int>)roleIdList);
		int lastPopularity = MoonChasingModel.Instance.GetPopularityValue();
		List<int> lastLevelList = new List<int>();
		foreach (int roleId in roleIdList)
		{
			EditTeamData editTeamDataById = MoonChasingBusinessModel.Instance.GetEditTeamDataById(roleId);
			lastLevelList.Add(editTeamDataById.Level);
		}
		Net.Instance.Call((ERequestMessageId)29331, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			AcceptEntrustResponse val2 = (AcceptEntrustResponse)msg;
			if (val2 == null)
			{
				MoonChasingBusinessModel.Instance.SetIsInDelegate(value: false);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21620);
				MoonChasingBusinessModel.Instance.SetIsInDelegate(value: false);
			}
			else
			{
				DelegationData? delegationData = MoonChasingBusinessModel.Instance.GetDelegationData(delegateId);
				int? num = delegationData?.BestEvaluateLevel;
				delegationData.SetBestEvaluateLevel(val2.EvaluationLevel);
				DelegationResultData delegationResultData = new DelegationResultData(delegateId);
				delegationResultData.IsTriggerEvent = val2.TriggerIdea;
				delegationResultData.TriggerEventRoleId = val2.TriggerIdeaRole;
				delegationResultData.BaseGold = val2.Gold;
				delegationResultData.BaseWish = val2.Wish;
				delegationResultData.Gold = val2.Gold;
				delegationResultData.Wish = val2.Wish;
				delegationResultData.LastPopularity = lastPopularity;
				delegationResultData.IsBest = num < val2.EvaluationLevel;
				delegationResultData.SetEvaluationLevel(val2.EvaluationLevel);
				delegationResultData.SetRoleResultData((IReadOnlyList<RoleGood>)val2.RoleGoods, (IReadOnlyList<RoleProperSettle>)val2.RoleProperSettle);
				delegationResultData.SetRoleIdList(roleIdList);
				MoonChasingBusinessModel.Instance.SetResultData(delegationResultData);
				BusinessTipsTravelData data = new BusinessTipsTravelData
				{
					RoleList = roleIdList,
					LastLevelList = lastLevelList,
					DelegateId = delegateId
				};
				OpenTipsTravelView(data);
				MoonChasingBusinessModel.Instance.ReplaceDelegationData(delegateId, val2.AddEntrust);
			}
		}), 0);
	}

	public void InvestRequest(int delegateId, int amount, int successRatio, int failRatio)
	{
		InvestRequest val = InvestRequest.Create();
		val.EntrustId = delegateId;
		val.Amount = amount;
		int coinItemId = BusinessConfig.Instance.GetCoinItemId();
		int originGold = InventoryModel.Instance.GetItemCountByConfigId(coinItemId);
		Net.Instance.Call((ERequestMessageId)16522, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			InvestResponse val2 = (InvestResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 1900057)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17799);
					MoonChasingBusinessModel.Instance.SetIsInDelegate(value: false);
					UiManager.Instance.CloseView(EUiViewName.BusinessTipsResultView);
					UiManager.Instance.NormalResetToView(EUiViewName.MoonChasingMainView);
				}
				else if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17799);
				}
				else if (amount == 0)
				{
					MoonChasingBusinessModel.Instance.GetResultData().Ratio = successRatio;
					OpenTipsFinishView();
				}
				else
				{
					MoonChasingBusinessModel.Instance.GetDelegationData(delegateId)?.SetBestEvaluateLevel(val2.EvaluationLevel);
					DelegationResultData resultData = MoonChasingBusinessModel.Instance.GetResultData();
					resultData.BaseGold = val2.BaseGold;
					resultData.Gold = val2.Gold;
					resultData.OriginGold = originGold;
					resultData.CostGold = amount;
					resultData.Ratio = (val2.Success ? successRatio : failRatio);
					resultData.IsInvestSuccess = val2.Success;
					resultData.IsBest = resultData.EvaluationLevel < val2.EvaluationLevel;
					resultData.SetEvaluationLevel(val2.EvaluationLevel);
					resultData.SaveInvestProperData((IReadOnlyList<RoleProperSettle>)val2.RoleProperSettle);
					EventSystem.Instance.Emit(EEventName.BusinessInvestResult);
				}
			}
		}), 0);
	}

	public void RoleTrainRequest(int roleId, int trainType)
	{
		RoleTrainRequest val = RoleTrainRequest.Create();
		val.RoleId = roleId;
		val.TrainType = trainType;
		EditTeamData editTeamDataById = MoonChasingBusinessModel.Instance.GetEditTeamDataById(roleId);
		EditTeamData lastEditTeamData = MoonChasingBusinessModel.Instance.DeepCopyEditTeamData(editTeamDataById);
		Net.Instance.Call((ERequestMessageId)15533, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoleTrainResponse val2 = (RoleTrainResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22364);
				}
				else
				{
					BusinessTipsShopData data = new BusinessTipsShopData
					{
						RoleId = roleId,
						IsMoreSuccessful = val2.GreatSucc,
						TrainType = trainType,
						LastData = lastEditTeamData
					};
					OpenTipsShopView(data);
				}
			}
		}), 0);
	}

	public void TrackMoonTargetRewardRequest(int id)
	{
		TrackMoonTargetRewardRequest val = TrackMoonTargetRewardRequest.Create();
		val.Id = id;
		Net.Instance.Call((ERequestMessageId)19837, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			TrackMoonTargetRewardResponse val2 = (TrackMoonTargetRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22364);
				}
				else
				{
					MoonChasingRewardModel.Instance.TakenRewardTargetData(id);
				}
			}
		}), 0);
	}

	public void RequestAllAvailableHandbookReward()
	{
		int handbookUnlockCount = MoonChasingModel.Instance.GetHandbookUnlockCount();
		List<int> handbookRewardIdList = MoonChasingModel.Instance.HandbookRewardIdList;
		List<int> list = new List<int>();
		foreach (int item in handbookRewardIdList)
		{
			HandbookRewardData handbookRewardDataById = MoonChasingModel.Instance.GetHandbookRewardDataById(item);
			if (handbookRewardDataById != null && handbookRewardDataById.GetState(handbookUnlockCount) == EHandbookRewardState.FinishedAndUnclaimed)
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			TrackMoonHandbookRewardRequest(list);
		}
	}

	public void TrackMoonHandbookRewardRequest(List<int> ids)
	{
		TrackMoonIllustratedRequest val = TrackMoonIllustratedRequest.Create();
		val.Ids.Add((IEnumerable<int>)ids);
		Net.Instance.Call((ERequestMessageId)21304, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TrackMoonIllustratedResponse val2 = (TrackMoonIllustratedResponse)msg;
			if (val2 != null)
			{
				foreach (int id in val2.Ids)
				{
					HandbookRewardData handbookRewardDataById = MoonChasingModel.Instance.GetHandbookRewardDataById(id);
					if (handbookRewardDataById != null)
					{
						handbookRewardDataById.Achieved = true;
					}
				}
				EventSystem.Instance.Emit(EEventName.TrackMoonHandbookUpdate);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CTrackMoonMemoryInfoRequest_003Ed__41))]
	public UniTask<List<IMemoryItemData>> TrackMoonMemoryInfoRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CTrackMoonMemoryInfoRequest_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<IMemoryItemData>>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrackMoonMemoryInfoRequest_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static MoonChasingController GetOrCreateInstance()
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
		_Instance = new MoonChasingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoonChasingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
