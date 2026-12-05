using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

[Controller(0)]
public class MotorFightController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MotorFightController _003C_003E4__this;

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
			MotorFightController motorFightController = _003C_003E4__this;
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
				MotorFightActivityData motorFightActivityData = motorFightController.GetMotorFightActivityData();
				if (motorFightActivityData == null)
				{
					result = false;
				}
				else
				{
					if (viewName == EUiViewName.MotorFightMainView)
					{
						val = UiManager.Instance.OpenViewAsync(EUiViewName.MotorFightMainView, motorFightActivityData).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnOpenSubView_003Ed__15>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestLastSavedLevelData_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorFightController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Expected Obj, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorFightController motorFightController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MotorFightLastSaveDataRequest val = MotorFightLastSaveDataRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)16858, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestLastSavedLevelData_003Ed__27>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MotorFightLastSaveDataResponse val3 = (MotorFightLastSaveDataResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrCode, 19578);
					}
					else
					{
						MotorFightActivityData motorFightActivityData = motorFightController.GetMotorFightActivityData();
						if (val3.Exists)
						{
							motorFightActivityData?.SetLastSavedLevelData(val3.LastSaveData);
						}
						else
						{
							motorFightActivityData?.SetLastSavedLevelData(null);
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
	private struct _003CRequestMyRankData_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorFightController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Expected Obj, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorFightController motorFightController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MotorFightRankListSelfDataRequest val = MotorFightRankListSelfDataRequest.Create();
					val.ActivityId = motorFightController.GetMotorFightActivityData().Id;
					val2 = Net.Instance.CallAsync((ERequestMessageId)28172, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestMyRankData_003Ed__25>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MotorFightRankListSelfDataResponse val3 = (MotorFightRankListSelfDataResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 18113);
					}
					else
					{
						motorFightController.GetMotorFightActivityData().UpdateMyRank(val3.SelfData);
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
	private struct _003CRequestRankDataList_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorFightController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Expected Obj, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Invalid comparison between Unknown and I4
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorFightController motorFightController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MotorFightRankListRequest val = MotorFightRankListRequest.Create();
					val.ActivityId = motorFightController.GetMotorFightActivityData().Id;
					val2 = Net.Instance.CallAsync((ERequestMessageId)22743, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRankDataList_003Ed__24>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MotorFightRankListResponse val3 = (MotorFightRankListResponse)val2.GetResult();
				if (val3 != null && (int)val3.ErrorCode != 3100142)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 22100);
					}
					else
					{
						motorFightController.GetMotorFightActivityData().UpdateFriendsRankList((IReadOnlyList<MotorFightPlayerRankingInfo>)val3.FriendData);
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

	private MotorFightActivityData? MotorFightActivityData;

	public bool IsNeedShowMotorFightMainView;

	private int LastLevelId;

	private int LastMotorFightRoleId;

	private int LastRealRoleId;

	private static MotorFightController? _Instance;

	public static MotorFightController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)26610, (Action<IMessage, CallbackStatus>)UpdateMotorFightLevel);
		Net.Instance.Register((ENotifyMessageId)22316, (Action<IMessage, CallbackStatus>)UpdateMotorFightItem);
		Net.Instance.Register((ENotifyMessageId)19840, (Action<IMessage, CallbackStatus>)UpdateMotorFightRole);
		Net.Instance.Register((ENotifyMessageId)28108, (Action<IMessage, CallbackStatus>)UpdateMotorFightTask);
		Net.Instance.Register((ENotifyMessageId)21599, (Action<IMessage, CallbackStatus>)UpdateMotorFightTalentTree);
		Net.Instance.Register((ENotifyMessageId)15356, (Action<IMessage, CallbackStatus>)OnMotorFightGameOver);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)26610);
		Net.Instance.UnRegister((ENotifyMessageId)22316);
		Net.Instance.UnRegister((ENotifyMessageId)19840);
		Net.Instance.UnRegister((ENotifyMessageId)28108);
		Net.Instance.UnRegister((ENotifyMessageId)21599);
		Net.Instance.UnRegister((ENotifyMessageId)15356);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
		throw new Exception("Method not implemented.");
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_MotorcycleBattleMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new MotorFightActivitySubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return MotorFightActivityData = new MotorFightActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		foreach (EUiViewName item in new List<EUiViewName>
		{
			EUiViewName.MotorFightMainView,
			EUiViewName.MotorFightLevelDetailView,
			EUiViewName.MotorFightRoleSelectView,
			EUiViewName.MotorFightTalentTreeView,
			EUiViewName.MotorFightHandBookView,
			EUiViewName.MotorFightRankView,
			EUiViewName.MotorFightRewardView
		})
		{
			if (UiManager.Instance.IsViewOpen(item))
			{
				return true;
			}
		}
		return false;
	}

	public MotorFightActivityData? GetMotorFightActivityData()
	{
		if (MotorFightActivityData == null)
		{
			Log.Instance.Error((ELogModule)319, (ELogAuthor)72, "摩托战斗活动数据不存在", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return MotorFightActivityData;
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__15))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateMotorFightLevel(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorFightLevelUpdateNotify val = (MotorFightLevelUpdateNotify)msg;
		GetMotorFightActivityData()?.UpdateLevelDataList((IReadOnlyList<MotorFightLevelPb>)val.MotorFightLevelPb, needEmit: true);
	}

	private void UpdateMotorFightItem(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorFightItemUpdateNotify val = (MotorFightItemUpdateNotify)msg;
		GetMotorFightActivityData()?.UpdateMotorFightItemDataList((IReadOnlyList<int>)val.UnlockedItem, needEmit: true);
	}

	private void UpdateMotorFightRole(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorFightRoleUpdateNotify val = (MotorFightRoleUpdateNotify)msg;
		GetMotorFightActivityData()?.UpdateRoleData((IReadOnlyList<int>)val.UnlockedRole, needEmit: true);
	}

	private void UpdateMotorFightTask(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorFightTaskUpdateNotify val = (MotorFightTaskUpdateNotify)msg;
		GetMotorFightActivityData()?.UpdateTaskData((IReadOnlyList<ConditionTask>)val.Task, needEmit: true);
	}

	private void UpdateMotorFightTalentTree(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorFightTalentTreeUpdateNotify val = (MotorFightTalentTreeUpdateNotify)msg;
		GetMotorFightActivityData()?.UpdateMotorFightTalentDataList((IReadOnlyList<MotorFightTalentPb>)val.Talent, needEmit: true);
	}

	private void OnMotorFightGameOver(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorFightGameOverNotify val = (MotorFightGameOverNotify)msg;
		Log.Instance.Info((ELogModule)319, (ELogAuthor)72, "摩托战斗结算通知", new ReadOnlySpan<(string, object)>(("isWin", (object)val.Win)));
		EventSystem.Instance.Emit(EEventName.MotorArrowGameOver);
		if (val.Win)
		{
			UiManager.Instance.OpenView(EUiViewName.MotorFightSuccessView, val.Result);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.MotorFightFailView);
		}
	}

	public void RequestUnlockTalentNode(int talentId, Action callback)
	{
		MotorFightTalentUpRequest val = MotorFightTalentUpRequest.Create();
		val.TalentId = talentId;
		Net.Instance.Call((ERequestMessageId)28481, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MotorFightTalentUpResponse val2 = (MotorFightTalentUpResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24183);
				}
				else
				{
					GetMotorFightActivityData()?.UpdateMotorFightTalentData(talentId);
					callback();
				}
			}
		}), 0);
	}

	public void RequestTaskReward(List<int> taskIds)
	{
		MotorFightOneKeyRewardRequest val = MotorFightOneKeyRewardRequest.Create();
		val.TaskIds.AddRange((IEnumerable<int>)taskIds);
		Net.Instance.Call((ERequestMessageId)27302, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MotorFightOneKeyRewardResponse val2 = (MotorFightOneKeyRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18713);
				}
				else
				{
					GetMotorFightActivityData()?.GetTaskReward(taskIds);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestRankDataList_003Ed__24))]
	public UniTask RequestRankDataList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRankDataList_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRankDataList_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestMyRankData_003Ed__25))]
	public UniTask RequestMyRankData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestMyRankData_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestMyRankData_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestSettlement(bool isShowSettleView, Action? callback = null)
	{
		MotorFightSettleRequest val = MotorFightSettleRequest.Create();
		Net.Instance.Call((ERequestMessageId)15544, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MotorFightSettleResponse val2 = (MotorFightSettleResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 19184);
				}
				else
				{
					callback?.Invoke();
					GetMotorFightActivityData().SetLastSavedLevelData(null);
					if (isShowSettleView)
					{
						int levelId = val2.Result.ResultCommon.LevelId;
						int totalScore = val2.Result.ResultCommon.TotalScore;
						MotorFightLevelData? levelDataById = GetMotorFightActivityData().GetLevelDataById(levelId);
						if (levelDataById != null && levelDataById.Type == EMotorFightLevelType.Endless && totalScore == 0)
						{
							LeaveInstanceDungeon();
						}
						else
						{
							if (val2.Win)
							{
								UiManager.Instance.OpenView(EUiViewName.MotorFightSuccessView, val2.Result);
							}
							else
							{
								UiManager.Instance.OpenView(EUiViewName.MotorFightFailView);
							}
							EventSystem.Instance.Emit(EEventName.MotorArrowGameOver);
						}
					}
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestLastSavedLevelData_003Ed__27))]
	public UniTask RequestLastSavedLevelData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestLastSavedLevelData_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestLastSavedLevelData_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void EnterMotorFightDungeonDirectly(int levelId, int roleId, bool isContinue = false)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		LastLevelId = levelId;
		LastMotorFightRoleId = roleId;
		MotorFightCtx val = MotorFightCtx.Create();
		val.LevelId = levelId;
		val.RoleId = roleId;
		val.Continue = isContinue;
		MotorFightRoleData motorFightRoleData = GetMotorFightActivityData().GetMotorFightRoleData(roleId);
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(motorFightRoleData.TrialRoleId);
		InstanceDungeonModel.Instance.InstanceEnterContentText.MotorFightCtx = val;
		LastRealRoleId = roleDataById.GetDataId();
		InstanceDungeonController.Instance.PrewarTeamFightRequest(0, new List<int> { LastRealRoleId });
	}

	public void ReChallengeMotorFightDungeon()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		MotorFightCtx val = MotorFightCtx.Create();
		val.LevelId = LastLevelId;
		val.RoleId = LastMotorFightRoleId;
		val.Continue = false;
		InstanceDungeonModel.Instance.InstanceEnterContentText.MotorFightCtx = val;
		InstanceDungeonController.Instance.PrewarTeamFightRequest(0, new List<int> { LastRealRoleId });
	}

	private void OnWorldDone()
	{
		if (IsNeedShowMotorFightMainView)
		{
			AddMainViewSplashTask();
		}
	}

	public void LeaveInstanceDungeon()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (MotorFightActivityData != null && !MotorFightActivityData.CheckIfClose())
		{
			IsNeedShowMotorFightMainView = true;
		}
		InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0);
	}

	private void AddMainViewSplashTask()
	{
		MotorFightActivityData activityData = GetMotorFightActivityData();
		if (activityData != null)
		{
			SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.None, ESplashScreenType.Other, () =>
			{
				UiManager.Instance.OpenView(EUiViewName.MotorFightMainView, activityData);
			});
			SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask);
		}
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		if (MotorFightActivityData != null && closeActivities.Contains(MotorFightActivityData.Id) && CheckInMotorFightDungeon())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MotorFightActivityEnd);
			confirmBoxDataNew.FunctionMap.Add(1, LeaveInstanceDungeon);
			confirmBoxDataNew.FunctionMap.Add(0, LeaveInstanceDungeon);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	public bool CheckInMotorFightDungeon()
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
			return valueOrDefault.InstSubType == 44;
		}
		return false;
	}

	public static MotorFightController GetOrCreateInstance()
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
		_Instance = new MotorFightController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorFightController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
