using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class ActivityDangoMonopolyController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestDice_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityDangoMonopolyController _003C_003E4__this;

		private ActivityDangoMonopolyData _003Cdata_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Expected Obj, but got Unknown
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDangoMonopolyController activityDangoMonopolyController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					_003Cdata_003E5__2 = activityDangoMonopolyController.Data;
					DangoMonopolyDiceRequest val = DangoMonopolyDiceRequest.Create();
					val.ActivityId = _003Cdata_003E5__2?.Id ?? 0;
					val2 = Net.Instance.CallAsync((ERequestMessageId)28719, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestDice_003Ed__16>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DangoMonopolyDiceResponse val3 = (DangoMonopolyDiceResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)19760, isShowTip: false))
				{
					_003Cdata_003E5__2?.SetIsDangoMoveProcess(isProcess: false);
				}
				else
				{
					_003Cdata_003E5__2?.ProtoDiceResponse(val3);
					activityDangoMonopolyController.RefreshActivityRedDot();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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
	private struct _003CRequestEnterNextBoard_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityDangoMonopolyController _003C_003E4__this;

		private ActivityDangoMonopolyData _003Cdata_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Expected Obj, but got Unknown
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDangoMonopolyController activityDangoMonopolyController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					_003Cdata_003E5__2 = activityDangoMonopolyController.Data;
					DangoMonopolyNextBoardRequest val = DangoMonopolyNextBoardRequest.Create();
					val.ActivityId = _003Cdata_003E5__2?.Id ?? 0;
					val2 = Net.Instance.CallAsync((ERequestMessageId)25531, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestEnterNextBoard_003Ed__17>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DangoMonopolyNextBoardResponse val3 = (DangoMonopolyNextBoardResponse)val2.GetResult();
				if (!ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)17475))
				{
					_003Cdata_003E5__2?.ProtoEnterNextBoardResponse(val3);
					activityDangoMonopolyController.RefreshActivityRedDot();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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
	private struct _003CRequestReceiveBoardReward_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityDangoMonopolyController _003C_003E4__this;

		public List<int> boardIdList;

		private ActivityDangoMonopolyData _003Cdata_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Expected Obj, but got Unknown
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDangoMonopolyController activityDangoMonopolyController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					_003Cdata_003E5__2 = activityDangoMonopolyController.Data;
					DangoMonopolyBoardRewardRequest val = DangoMonopolyBoardRewardRequest.Create();
					val.ActivityId = _003Cdata_003E5__2?.Id ?? 0;
					val.BoardIds.AddRange((IEnumerable<int>)boardIdList);
					val2 = Net.Instance.CallAsync((ERequestMessageId)17856, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestReceiveBoardReward_003Ed__14>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DangoMonopolyBoardRewardResponse val3 = (DangoMonopolyBoardRewardResponse)val2.GetResult();
				if (!ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)16244))
				{
					_003Cdata_003E5__2?.ProtoReceiveBoardRewardResponse(boardIdList);
					activityDangoMonopolyController.RefreshActivityRedDot();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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
	private struct _003CRequestReceiveGridReward_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityDangoMonopolyController _003C_003E4__this;

		private ActivityDangoMonopolyData _003Cdata_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Expected Obj, but got Unknown
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDangoMonopolyController activityDangoMonopolyController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					_003Cdata_003E5__2 = activityDangoMonopolyController.Data;
					DangoMonopolyGridRewardRequest val = DangoMonopolyGridRewardRequest.Create();
					val.ActivityId = _003Cdata_003E5__2?.Id ?? 0;
					val2 = Net.Instance.CallAsync((ERequestMessageId)22816, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestReceiveGridReward_003Ed__15>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DangoMonopolyGridRewardResponse val3 = (DangoMonopolyGridRewardResponse)val2.GetResult();
				if (!ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)19958))
				{
					_003Cdata_003E5__2?.ProtoReceiveGridRewardResponse();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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
	private struct _003CRequestReceiveTaskReward_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityDangoMonopolyController _003C_003E4__this;

		public List<int> taskIdList;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Expected Obj, but got Unknown
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDangoMonopolyController activityDangoMonopolyController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ActivityDangoMonopolyData data = activityDangoMonopolyController.Data;
					DangoMonopolyTaskRewardRequest val = DangoMonopolyTaskRewardRequest.Create();
					val.ActivityId = data?.Id ?? 0;
					val.TaskIds.AddRange((IEnumerable<int>)taskIdList);
					val2 = Net.Instance.CallAsync((ERequestMessageId)17488, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestReceiveTaskReward_003Ed__13>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DangoMonopolyTaskRewardResponse val3 = (DangoMonopolyTaskRewardResponse)val2.GetResult();
				ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)24459);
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

	public ActivityDangoMonopolyData? Data;

	private static ActivityDangoMonopolyController? _Instance;

	public static ActivityDangoMonopolyController Instance => _Instance;

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		Data = new ActivityDangoMonopolyData();
		return Data;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityMonopoly";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewDangoMonopoly();
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)19431, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoMonopolyTaskUpdateNotify val = (DangoMonopolyTaskUpdateNotify)msg;
			Data?.ProtoTaskUpdateNotify(new List<DangoMonopolyTaskData>((IEnumerable<DangoMonopolyTaskData>)val.TaskDatas));
		}));
		Net.Instance.Register((ENotifyMessageId)16860, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoMonopolySceneGridInfoNotify info = (DangoMonopolySceneGridInfoNotify)msg;
			Data?.ProtoSceneGridInfoNotify(info);
		}));
		Net.Instance.Register((ENotifyMessageId)26682, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoMonopolyTaskAddNotify val = (DangoMonopolyTaskAddNotify)msg;
			Data?.ProtoTaskAddNotify((IEnumerable<DangoMonopolyTaskData>)val.TaskDatas);
		}));
		Net.Instance.Register((ENotifyMessageId)26204, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoMonopolyTaskRemoveNotify val = (DangoMonopolyTaskRemoveNotify)msg;
			Data?.ProtoTaskRemoveNotify((IEnumerable<int>)val.TaskIds);
		}));
		Net.Instance.Register((ENotifyMessageId)16666, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoMonopolyRewardNotify response = (DangoMonopolyRewardNotify)msg;
			Data?.ProtoRewardNotify(response);
		}));
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)19431);
		Net.Instance.UnRegister((ENotifyMessageId)16860);
		Net.Instance.UnRegister((ENotifyMessageId)26682);
		Net.Instance.UnRegister((ENotifyMessageId)26204);
		Net.Instance.UnRegister((ENotifyMessageId)16666);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)EventWorldDone);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, EventCommonItemCountAnyChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)EventWorldDone);
		EventSystem.Instance.Remove<int, int>(EEventName.OnCommonItemCountAnyChange, EventCommonItemCountAnyChange);
	}

	private static ActivityDangoMonopolyController? GetController()
	{
		return ActivityManager.GetActivityController((ActivityType)47) as ActivityDangoMonopolyController;
	}

	public ActivityDangoMonopolyData? GetData()
	{
		return GetController()?.Data;
	}

	public void RefreshActivityRedDot()
	{
		int? num = Data?.Id;
		if (num.HasValue)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, num.Value);
		}
	}

	[AsyncStateMachine(typeof(_003CRequestReceiveTaskReward_003Ed__13))]
	public UniTask RequestReceiveTaskReward(List<int> taskIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestReceiveTaskReward_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.taskIdList = taskIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestReceiveTaskReward_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestReceiveBoardReward_003Ed__14))]
	public UniTask RequestReceiveBoardReward(List<int> boardIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestReceiveBoardReward_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.boardIdList = boardIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestReceiveBoardReward_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestReceiveGridReward_003Ed__15))]
	public UniTask RequestReceiveGridReward()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestReceiveGridReward_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestReceiveGridReward_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestDice_003Ed__16))]
	public UniTask RequestDice()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestDice_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestDice_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestEnterNextBoard_003Ed__17))]
	public UniTask RequestEnterNextBoard()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestEnterNextBoard_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestEnterNextBoard_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void EventWorldDone()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ActivityDangoMonopolyData? data = Data;
		if (data != null)
		{
			UniTaskExtensions.Forget(data.DelayUpdateCameraMove());
		}
		ActivityDangoMonopolyData? data2 = Data;
		if (data2 != null && data2.IsInTheDungeon())
		{
			Data.RecordKismetSetting();
		}
	}

	private void EventCommonItemCountAnyChange(int id, int _)
	{
		if (id == Data?.DiceItemId)
		{
			EventSystem.Instance.Emit(EEventName.RedDotUpdateDangoMonopolyNum);
			RefreshActivityRedDot();
		}
	}

	public static ActivityDangoMonopolyController GetOrCreateInstance()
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
		_Instance = new ActivityDangoMonopolyController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityDangoMonopolyController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
