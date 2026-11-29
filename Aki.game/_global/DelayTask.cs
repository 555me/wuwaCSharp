using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class DelayTask : TaskBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnRun_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DelayTask _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DelayTask CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b0;
				}
				if (CS_0024_003C_003E8__locals5.RunHandle == null || !CS_0024_003C_003E8__locals5.RunHandle())
				{
					TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						CS_0024_003C_003E8__locals5.DelayPromise.TrySetResult(true);
					}), (float)CS_0024_003C_003E8__locals5.DelayTime, (Stat)null, (string)null, true, 1f);
					val = CS_0024_003C_003E8__locals5.DelayPromise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnRun_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_00b0;
				}
				result = false;
				goto end_IL_000e;
				IL_00b0:
				val.GetResult();
				result = true;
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

	private const int DEFAULT_DELAY_TIME = 1000;

	private readonly Func<bool>? RunHandle;

	private readonly int DelayTime;

	private readonly UniTaskCompletionSource<bool> DelayPromise = new UniTaskCompletionSource<bool>();

	public DelayTask(string name, Func<bool>? runHandle = null, Func<bool>? initHandle = null, int delay = 1000, Action<bool>? finishedCallback = null)
		: base(name, initHandle, finishedCallback)
	{
		RunHandle = runHandle;
		DelayTime = Math.Max(delay, 20);
	}

	[AsyncStateMachine(typeof(_003COnRun_003Ed__5))]
	protected override UniTask<bool> OnRun()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnRun_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnRun_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
