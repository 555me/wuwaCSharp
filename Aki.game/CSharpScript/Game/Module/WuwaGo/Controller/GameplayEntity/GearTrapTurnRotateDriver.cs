using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

internal class GearTrapTurnRotateDriver
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRun_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GearTrapTurnRotateDriver _003C_003E4__this;

		private Awaiter<UniTaskVoid> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Expected Obj, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Expected Obj, but got Unknown
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GearTrapTurnRotateDriver CS_0024_003C_003E8__locals14 = _003C_003E4__this;
			try
			{
				Awaiter<UniTaskVoid> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0116;
				}
				if (CS_0024_003C_003E8__locals14.Entity.IsActorValid())
				{
					if (CS_0024_003C_003E8__locals14.DurationMs > 0 && !CS_0024_003C_003E8__locals14.StartRotator.Equals(CS_0024_003C_003E8__locals14.TargetRotator, GearTrapController.RotationTolerance))
					{
						CS_0024_003C_003E8__locals14.TickHandle = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
						{
							CS_0024_003C_003E8__locals14.OnTick();
						}), (float)CS_0024_003C_003E8__locals14.TickIntervalMs, 1f, (Stat)null, (string)null, true);
						CS_0024_003C_003E8__locals14.TimeoutHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
						{
							CS_0024_003C_003E8__locals14.OnTimeout();
						}), (float)Math.Max(CS_0024_003C_003E8__locals14.TickIntervalMs * 2, CS_0024_003C_003E8__locals14.DurationMs * 2), (Stat)null, (string)null, true, 1f);
						val = CS_0024_003C_003E8__locals14.Done.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UniTaskVoid>, _003CRun_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_0116;
					}
					CS_0024_003C_003E8__locals14.ApplyRotator(CS_0024_003C_003E8__locals14.TargetRotator);
				}
				goto end_IL_000e;
				IL_0116:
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

	private readonly Rotator StartRotator = Rotator.Create();

	private readonly Rotator TargetRotator = Rotator.Create();

	private readonly Rotator CurrentRotator = Rotator.Create();

	private TimerHandle? TickHandle;

	private TimerHandle? TimeoutHandle;

	private int ElapsedMs;

	private bool Resolved;

	private readonly WuWaGoGameplayEntityBase Entity;

	private readonly int DurationMs;

	private readonly int TickIntervalMs;

	public GearTrapTurnRotateDriver(WuWaGoGameplayEntityBase entity, Rotator startRotator, Rotator targetRotator, int durationMs, int tickIntervalMs)
	{
		Entity = entity;
		DurationMs = durationMs;
		TickIntervalMs = tickIntervalMs;
		StartRotator.DeepCopy(startRotator);
		TargetRotator.DeepCopy(targetRotator);
	}

	[AsyncStateMachine(typeof(_003CRun_003Ed__12))]
	public UniTask Run()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRun_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRun_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTick()
	{
		if (!Entity.IsActorValid())
		{
			Finish();
			return;
		}
		ElapsedMs += TickIntervalMs;
		float num = Math.Min(1f, (float)ElapsedMs / (float)DurationMs);
		Rotator.Lerp(StartRotator, TargetRotator, num, CurrentRotator);
		ApplyRotator(CurrentRotator);
		if (num >= 1f)
		{
			Finish();
		}
	}

	private void OnTimeout()
	{
		Finish();
	}

	private void ApplyRotator(Rotator rotator)
	{
		if (Entity.IsActorValid())
		{
			Entity.SetActorWorldRotation(rotator);
		}
	}

	private void Finish()
	{
		if (!Resolved)
		{
			if (Entity.IsActorValid())
			{
				ApplyRotator(TargetRotator);
			}
			Cancel();
		}
	}

	public void Cancel()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (!Resolved)
		{
			Resolved = true;
			TimerHandle? tickHandle = TickHandle;
			if (tickHandle != null && tickHandle.Valid())
			{
				TimerSystem.Instance.Remove(TickHandle);
			}
			TimerHandle? timeoutHandle = TimeoutHandle;
			if (timeoutHandle != null && timeoutHandle.Valid())
			{
				TimerSystem.Instance.Remove(TimeoutHandle);
			}
			Done.SetResult(default(UniTaskVoid));
		}
	}
}
