using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

[Controller(0)]
public class DailyActivityController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestDailyActivityData_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					LivenessRequest val = LivenessRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)20713, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestDailyActivityData_003Ed__7>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				LivenessResponse val3 = (LivenessResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else
				{
					DailyActivityModel.Instance.RefreshDailyActivityData(val3.LivenessInfo);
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
	private struct _003CRequestDailyActivityTaskRewardAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<int> taskIds;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					LivenessTaskTakeRequest val = LivenessTaskTakeRequest.Create();
					val.TaskIds.AddRange((IEnumerable<int>)taskIds);
					val2 = Net.Instance.CallAsync((ERequestMessageId)18666, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestDailyActivityTaskRewardAsync_003Ed__8>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				LivenessTaskTakeResponse val3 = (LivenessTaskTakeResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode == 0)
				{
					result = true;
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 17331);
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

	private static DailyActivityController? _Instance;

	public static DailyActivityController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)28216, (Action<IMessage, CallbackStatus>)OnReceiveDailyActivityUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)15025, (Action<IMessage, CallbackStatus>)OnReceiveDailyActivityRefreshNotify);
		Net.Instance.Register((ENotifyMessageId)17062, (Action<IMessage, CallbackStatus>)OnReceiveDailyActivityValueNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28216);
		Net.Instance.UnRegister((ENotifyMessageId)15025);
		Net.Instance.UnRegister((ENotifyMessageId)17062);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Add(EEventName.CrossDay, (Action)OnCrossDay);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Remove(EEventName.CrossDay, (Action)OnCrossDay);
	}

	private void OnLoadingNetDataDone()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		DailyActivityModel.Instance.InitGoalData();
		UniTaskExtensions.Forget<bool>(RequestDailyActivityData());
	}

	private void OnCrossDay()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(RequestDailyActivityData(), (Action<bool>)((bool success) =>
		{
			EventSystem.Instance.Emit(EEventName.DailyUpdateNotify);
		})));
	}

	[AsyncStateMachine(typeof(_003CRequestDailyActivityData_003Ed__7))]
	public UniTask<bool> RequestDailyActivityData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestDailyActivityData_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestDailyActivityData_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestDailyActivityTaskRewardAsync_003Ed__8))]
	public UniTask<bool> RequestDailyActivityTaskRewardAsync(List<int> taskIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestDailyActivityTaskRewardAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.taskIds = taskIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestDailyActivityTaskRewardAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestDailyActivityReward(List<int> goalIds, Action? onRewardClose = null)
	{
		if (goalIds.Count == 0)
		{
			Log.Instance.Warn((ELogModule)291, (ELogAuthor)38, "RequestDailyActivityReward GoalIds is empty", default(ReadOnlySpan<(string, object)>));
			return;
		}
		LivenessTakeRequest val = LivenessTakeRequest.Create();
		val.Ids.AddRange((IEnumerable<int>)goalIds);
		Net.Instance.Call((ERequestMessageId)20597, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)responseAction, 0);
		void responseAction(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			LivenessTakeResponse val2 = (LivenessTakeResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					RepeatedField<int> ids = val2.Ids;
					int[] array = new int[ids.Count];
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = ids[i];
					}
					DailyActivityModel.Instance.RefreshActivityInfo(array);
					if (onRewardClose != null)
					{
						onRewardClose();
					}
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19798);
				}
			}
		}
	}

	private void OnReceiveDailyActivityUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		LivenessUpdateNotify val = (LivenessUpdateNotify)msg;
		DailyActivityModel.Instance.UpdateDailyActivityData(val.LivenessInfo);
	}

	private void OnReceiveDailyActivityRefreshNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		LivenessRefreshNotify val = (LivenessRefreshNotify)msg;
		DailyActivityModel.Instance.RefreshDailyActivityData(val.LivenessInfo);
	}

	private void OnReceiveDailyActivityValueNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		LivenessCountUpdateNotify val = (LivenessCountUpdateNotify)msg;
		DailyActivityModel.Instance.RefreshActivityValue(val.LivenessCount);
	}

	public void RequestAllAvailableActivityReward()
	{
		Dictionary<int, DailyActivityDefine.IActivityGoalData> dailyActivityGoalMap = DailyActivityModel.Instance.DailyActivityGoalMap;
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, DailyActivityDefine.IActivityGoalData> item in dailyActivityGoalMap)
		{
			int key = item.Key;
			if (item.Value.State == EDailyActiveState.FinishedAndNotTaken)
			{
				list.Add(key);
			}
		}
		RequestDailyActivityReward(list);
	}

	public static DailyActivityController GetOrCreateInstance()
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
		_Instance = new DailyActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DailyActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
