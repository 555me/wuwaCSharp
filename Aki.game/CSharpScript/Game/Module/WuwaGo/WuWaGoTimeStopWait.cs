using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.WuwaGo;

internal class WuWaGoTimeStopWait(int durationMs) : IWuWaGoTimeStopParticipant
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRun_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EWuWaGoTimeStopWaitResult> _003C_003Et__builder;

		public WuWaGoTimeStopWait _003C_003E4__this;

		private Awaiter<EWuWaGoTimeStopWaitResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoTimeStopWait wuWaGoTimeStopWait = _003C_003E4__this;
			EWuWaGoTimeStopWaitResult result;
			try
			{
				Awaiter<EWuWaGoTimeStopWaitResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b5;
				}
				wuWaGoTimeStopWait.TimerHandle = TimerSystem.Instance.Delay((TTimerAction)wuWaGoTimeStopWait.OnCompleted, (float)wuWaGoTimeStopWait.durationMs, (Stat)null, (string)null, true, 1f);
				if (wuWaGoTimeStopWait.TimerHandle != null)
				{
					wuWaGoTimeStopWait.UnregisterTimeStop = WuWaGoTimeStop.Register(wuWaGoTimeStopWait);
					val = wuWaGoTimeStopWait.Done.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EWuWaGoTimeStopWaitResult>, _003CRun_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00b5;
				}
				result = EWuWaGoTimeStopWaitResult.Canceled;
				goto end_IL_000e;
				IL_00b5:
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

	private readonly CustomPromise<EWuWaGoTimeStopWaitResult> Done = new CustomPromise<EWuWaGoTimeStopWaitResult>();

	private TimerHandle? TimerHandle;

	private Action? UnregisterTimeStop;

	private bool Resolved;

	public bool PausedByTimeStop { get; set; }

	[AsyncStateMachine(typeof(_003CRun_003Ed__10))]
	public UniTask<EWuWaGoTimeStopWaitResult> Run()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRun_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EWuWaGoTimeStopWaitResult>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRun_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PauseByTimeStop()
	{
		WuWaGoTimeStop.PauseTimerHandle(TimerHandle);
	}

	public void ResumeByTimeStop()
	{
		WuWaGoTimeStop.ResumeTimerHandle(TimerHandle);
	}

	public void CancelByTimeStop(string reason)
	{
		Finish(EWuWaGoTimeStopWaitResult.Canceled);
	}

	private void OnCompleted(float delta)
	{
		Finish(EWuWaGoTimeStopWaitResult.Completed);
	}

	private void Finish(EWuWaGoTimeStopWaitResult result)
	{
		if (!Resolved)
		{
			Resolved = true;
			UnregisterTimeStop?.Invoke();
			UnregisterTimeStop = null;
			TimerHandle? timerHandle = TimerHandle;
			if (timerHandle != null && timerHandle.Valid())
			{
				TimerSystem.Instance.Remove(TimerHandle);
			}
			Done.SetResult(result);
		}
	}
}
