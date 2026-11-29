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

[Controller(0)]
public class WeeklyChallengeController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestWeeklyFrameworkInfo_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected Obj, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008b;
				}
				if (FunctionModel.Instance.IsOpen(EFunctionType.WeeklyChallenge))
				{
					WeeklyFrameworkInfoRequest val2 = WeeklyFrameworkInfoRequest.Create();
					val = Net.Instance.CallAsync((ERequestMessageId)25857, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestWeeklyFrameworkInfo_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_008b;
				}
				result = false;
				goto end_IL_0007;
				IL_008b:
				WeeklyFrameworkInfoResponse val3 = (WeeklyFrameworkInfoResponse)val.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					result = false;
				}
				else
				{
					WeeklyChallengeModel.Instance.RefreshData(val3.FrameworkInfo);
					result = true;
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

	private static WeeklyChallengeController? _Instance;

	public static WeeklyChallengeController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)27761, (Action<IMessage, CallbackStatus>)OnReceiveWeeklyFrameworkUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)27761);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
	}

	private void OnLoadingNetDataDone()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		WeeklyChallengeModel.Instance.InitGoalData();
		UniTaskExtensions.Forget<bool>(RequestWeeklyFrameworkInfo());
	}

	[AsyncStateMachine(typeof(_003CRequestWeeklyFrameworkInfo_003Ed__6))]
	public UniTask<bool> RequestWeeklyFrameworkInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestWeeklyFrameworkInfo_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestWeeklyFrameworkInfo_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestWeeklyFrameworkScoreReward(List<int> taskIds)
	{
		WeeklyFrameworkScoreRewardRequest val = WeeklyFrameworkScoreRewardRequest.Create();
		val.TaskIds.AddRange((IEnumerable<int>)taskIds);
		Net.Instance.Call((ERequestMessageId)29144, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)ResponseAction, 0);
		void ResponseAction(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			WeeklyFrameworkScoreRewardResponse val2 = (WeeklyFrameworkScoreRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23338);
				}
				else
				{
					WeeklyChallengeModel.Instance.OnScoreTasksClaimed(taskIds);
				}
			}
		}
	}

	private void OnReceiveWeeklyFrameworkUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		WeeklyFrameworkInfoUpdateNotify val = (WeeklyFrameworkInfoUpdateNotify)msg;
		WeeklyChallengeModel.Instance.RefreshData(val.FrameworkInfo);
	}

	public static WeeklyChallengeController GetOrCreateInstance()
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
		_Instance = new WeeklyChallengeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeeklyChallengeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
