using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Login;

public class LoginGateWayPingTest
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStart_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoginGateWayPingTest _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoginGateWayPingTest loginGateWayPingTest = _003C_003E4__this;
			try
			{
				LoginGateWayPingTest loginGateWayPingTest2;
				UniTaskCompletionSource tcs;
				Awaiter val2;
				if (num != 0)
				{
					loginGateWayPingTest2 = _003C_003E4__this;
					tcs = new UniTaskCompletionSource();
					loginGateWayPingTest.Result = EGateWayPingResult.None;
					FKuroGateWayPingCallBack val = DelegateUtils.ToManualReleaseDelegate<FKuroGateWayPingCallBack>((Delegate)new Action<string, int, double, EKuroNetworkPingResponseStatus>(PingTestCallBack));
					UKuroStaticLibrary.PingGateWay(loginGateWayPingTest.Host, loginGateWayPingTest.Port, (float)loginGateWayPingTest.TimeoutMs, "", ref val);
					UniTask task = tcs.Task;
					val2 = task.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStart_003Ed__6>(ref val2, ref this);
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
				void PingTestCallBack(string address, int port, double time, EKuroNetworkPingResponseStatus pingResult)
				{
					//IL_0021: Unknown result type (might be due to invalid IL or missing references)
					if (loginGateWayPingTest2.Result == EGateWayPingResult.Stop)
					{
						tcs.TrySetResult();
					}
					else
					{
						loginGateWayPingTest2.Result = (((int)pingResult == 0) ? EGateWayPingResult.Success : EGateWayPingResult.Fail);
						DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<string, int, double, EKuroNetworkPingResponseStatus>(PingTestCallBack));
						loginGateWayPingTest2.PingCostMs = time;
						tcs.TrySetResult();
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

	private readonly int TimeoutMs = 2000;

	public string Host;

	public int Port;

	public double PingCostMs;

	private EGateWayPingResult Result;

	public LoginGateWayPingTest(string host, int port, int timeoutMs)
	{
		Host = host;
		Port = port;
		TimeoutMs = timeoutMs;
	}

	[AsyncStateMachine(typeof(_003CStart_003Ed__6))]
	public UniTask Start()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStart_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStart_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Stop()
	{
		Result = EGateWayPingResult.Stop;
	}

	public EGateWayPingResult GetResult()
	{
		return Result;
	}
}
