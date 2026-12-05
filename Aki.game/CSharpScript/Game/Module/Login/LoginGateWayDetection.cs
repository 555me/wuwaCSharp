using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Login;

public class LoginGateWayDetection
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStart_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoginGateWayDetection _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoginGateWayDetection loginGateWayDetection = _003C_003E4__this;
			try
			{
				Awaiter val2;
				List<LoginGateWayPingTest>.Enumerator enumerator;
				if (num != 0)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Host", loginGateWayDetection.Host);
					buffer[1] = ("Port", loginGateWayDetection.Port);
					instance.Info((ELogModule)55, (ELogAuthor)64, "[登录网关]->网关检测开始", (ReadOnlySpan<(string, object)>)buffer);
					List<UniTask> list = new List<UniTask>();
					enumerator = loginGateWayDetection.PingTests.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							LoginGateWayPingTest current = enumerator.Current;
							list.Add(current.Start());
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStart_003Ed__11>(ref val2, ref this);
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
				double num2 = 0.0;
				enumerator = loginGateWayDetection.PingTests.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						LoginGateWayPingTest current2 = enumerator.Current;
						if (current2.GetResult() == EGateWayPingResult.Success)
						{
							loginGateWayDetection.IsSuccessInner = true;
						}
						num2 += current2.PingCostMs;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				loginGateWayDetection.AvgLatencyMsInner = num2 / (double)loginGateWayDetection.DetectCount;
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

	private readonly int DetectCount = 1;

	public string Host;

	public int Port;

	private readonly List<LoginGateWayPingTest> PingTests = new List<LoginGateWayPingTest>();

	private bool IsSuccessInner;

	private double AvgLatencyMsInner;

	public bool IsSuccess => IsSuccessInner;

	public double AvgLatencyMs => AvgLatencyMsInner;

	public LoginGateWayDetection(string host, int port, int detectCount, int timeOutMs)
	{
		Host = host;
		Port = port;
		DetectCount = detectCount;
		for (int i = 0; i < DetectCount; i++)
		{
			LoginGateWayPingTest item = new LoginGateWayPingTest(host, port, timeOutMs);
			PingTests.Add(item);
		}
	}

	[AsyncStateMachine(typeof(_003CStart_003Ed__11))]
	public UniTask Start()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStart_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStart_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Stop()
	{
		foreach (LoginGateWayPingTest pingTest in PingTests)
		{
			pingTest.Stop();
		}
		IsSuccessInner = false;
	}

	public List<double> GetPingCosts()
	{
		List<double> list = new List<double>(PingTests.Count);
		foreach (LoginGateWayPingTest pingTest in PingTests)
		{
			list.Add(pingTest.PingCostMs);
		}
		return list;
	}
}
