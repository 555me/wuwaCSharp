using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo;

internal class WuWaGoMontagePlayer(UAnimInstance animInstance, UAnimMontage montage, EWuWaGoMontageWaitMode waitMode) : IWuWaGoTimeStopParticipant
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlay_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoMontagePlayer _003C_003E4__this;

		private Awaiter<UniTaskVoid> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Expected Obj, but got Unknown
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoMontagePlayer wuWaGoMontagePlayer = _003C_003E4__this;
			try
			{
				Awaiter<UniTaskVoid> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0157;
				}
				float num2 = wuWaGoMontagePlayer.animInstance.Montage_Play(wuWaGoMontagePlayer.montage, wuWaGoMontagePlayer.GetMontagePlayRate(), (EMontagePlayReturnType)0, 0f, true);
				if (!(num2 <= 0f))
				{
					if (wuWaGoMontagePlayer.waitMode == EWuWaGoMontageWaitMode.BlendingOut)
					{
						wuWaGoMontagePlayer.animInstance.OnMontageBlendingOut.Add((Action<UAnimMontage, bool>)wuWaGoMontagePlayer.OnMontageBlendingOut);
					}
					wuWaGoMontagePlayer.animInstance.OnMontageEnded.Add((Action<UAnimMontage, bool>)wuWaGoMontagePlayer.OnMontageEnded);
					float num3 = Math.Max(0f, num2 * 1000f + 10000f);
					wuWaGoMontagePlayer.TimerHandle = TimerSystem.Instance.Delay((TTimerAction)wuWaGoMontagePlayer.OnTimeout, num3, (Stat)null, (string)null, true, 1f);
					wuWaGoMontagePlayer.UnregisterTimeStop = WuWaGoTimeStop.Register(wuWaGoMontagePlayer);
					val = wuWaGoMontagePlayer.Done.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UniTaskVoid>, _003CPlay_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0157;
				}
				Log.Instance.Error((ELogModule)351, (ELogAuthor)19, "Montage_Play 返回长度<=0，未播放", new ReadOnlySpan<(string, object)>(("montage", (object)wuWaGoMontagePlayer.montage)));
				goto end_IL_000e;
				IL_0157:
				val.GetResult();
				end_IL_000e:;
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

	private readonly CustomPromise<UniTaskVoid> Done = new CustomPromise<UniTaskVoid>();

	private TimerHandle? TimerHandle;

	private Action? UnregisterTimeStop;

	private bool Resolved;

	public bool PausedByTimeStop { get; set; }

	[AsyncStateMachine(typeof(_003CPlay_003Ed__12))]
	public UniTask Play()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlay_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlay_003Ed__12>(ref obj);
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
		Finish();
	}

	private float GetMontagePlayRate()
	{
		return WuWaGoUtil.GetMontagePlayRate();
	}

	private void OnMontageBlendingOut(UAnimMontage? montage1, bool bInterrupted)
	{
		if (montage1 == montage)
		{
			Finish();
		}
	}

	private void OnMontageEnded(UAnimMontage? montage1, bool bInterrupted)
	{
		if (montage1 == montage)
		{
			Finish();
		}
	}

	private void OnTimeout(float delta)
	{
		Log.Instance.Warn((ELogModule)351, (ELogAuthor)19, "Montage 超时兜底触发", new ReadOnlySpan<(string, object)>(("montage", (object)montage)));
		Finish();
	}

	private void Finish()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (!Resolved)
		{
			Resolved = true;
			UnregisterTimeStop?.Invoke();
			UnregisterTimeStop = null;
			animInstance.OnMontageBlendingOut.Remove((Action<UAnimMontage, bool>)OnMontageBlendingOut);
			animInstance.OnMontageEnded.Remove((Action<UAnimMontage, bool>)OnMontageEnded);
			TimerHandle? timerHandle = TimerHandle;
			if (timerHandle != null && timerHandle.Valid())
			{
				TimerSystem.Instance.Remove(TimerHandle);
			}
			Done.SetResult(default(UniTaskVoid));
		}
	}
}
