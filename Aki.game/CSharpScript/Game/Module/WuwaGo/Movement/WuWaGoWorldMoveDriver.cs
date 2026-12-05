using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.WuwaGo.Model;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Movement;

public class WuWaGoWorldMoveDriver : IWuWaGoTimeStopParticipant
{
	private enum EWorldMovePhase
	{
		Running,
		Settling
	}

	private interface IMoveTargetRuntime
	{
		WuWaGoBaseUnit? Unit { get; }

		AActor? Actor { get; }

		Vector StartLocation { get; }

		Vector TargetLocation { get; }
	}

	private class MoveTargetRuntime : IMoveTargetRuntime
	{
		public WuWaGoBaseUnit? Unit { get; init; }

		public AActor? Actor { get; init; }

		public required Vector StartLocation { get; init; }

		public required Vector TargetLocation { get; init; }
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRun_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public WuWaGoWorldMoveDriver _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Expected Obj, but got Unknown
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Expected Obj, but got Unknown
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoWorldMoveDriver wuWaGoWorldMoveDriver = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0192;
				}
				wuWaGoWorldMoveDriver.CacheRuntimeTargets();
				if (wuWaGoWorldMoveDriver.RuntimeTargets.Count == 0)
				{
					result = true;
				}
				else
				{
					Func<bool>? shouldAbort = wuWaGoWorldMoveDriver.Options.ShouldAbort;
					if (shouldAbort != null && shouldAbort())
					{
						wuWaGoWorldMoveDriver.Finish(applyFinalAlpha: false, completed: false);
						result = false;
					}
					else
					{
						wuWaGoWorldMoveDriver.CurrentAnchor.DeepCopy(wuWaGoWorldMoveDriver.FromWorldPosition);
						if (!(wuWaGoWorldMoveDriver.Distance <= (double)wuWaGoWorldMoveDriver.ArriveTolerance) && !wuWaGoWorldMoveDriver.WorldDelta.IsNearlyZero(9.999999747378752E-05))
						{
							wuWaGoWorldMoveDriver.Options.Hooks?.OnStart?.Invoke();
							wuWaGoWorldMoveDriver.TickHandle = TimerSystem.Instance.Forever((TTimerAction)wuWaGoWorldMoveDriver.OnTick, (float)wuWaGoWorldMoveDriver.TickIntervalMs, 1f, (Stat)null, (string)null, true);
							wuWaGoWorldMoveDriver.TimeoutHandle = TimerSystem.Instance.Delay((TTimerAction)wuWaGoWorldMoveDriver.OnTimeout, (float)(int)wuWaGoWorldMoveDriver.TimeoutMs, (Stat)null, (string)null, true, 1f);
							wuWaGoWorldMoveDriver.UnregisterTimeStop = WuWaGoTimeStop.Register(wuWaGoWorldMoveDriver, wuWaGoWorldMoveDriver.Options.TimeStopPolicy.GetValueOrDefault());
							val = wuWaGoWorldMoveDriver.Done.Promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRun_003Ed__38>(ref val, ref this);
								return;
							}
							goto IL_0192;
						}
						wuWaGoWorldMoveDriver.ApplyAlpha(1f);
						result = true;
					}
				}
				goto end_IL_000e;
				IL_0192:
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

	private const int DEFAULT_ARRIVE_TOLERANCE = 5;

	private const int DEFAULT_DURATION_MS = 300;

	private const int DEFAULT_TICK_INTERVAL_MS = 20;

	private const int DEFAULT_SETTLE_DURATION_MS = 60;

	private const float DEFAULT_SAFE_TIMEOUT_RATIO = 1.5f;

	private const float DEFAULT_EARLY_STOP_STEP_RATIO = 1f;

	private readonly CustomPromise<bool> Done = new CustomPromise<bool>();

	private readonly List<IMoveTargetRuntime> RuntimeTargets = new List<IMoveTargetRuntime>();

	private readonly Vector FromWorldPosition = Vector.Create();

	private readonly Vector ToWorldPosition = Vector.Create();

	private readonly Vector WorldDelta = Vector.Create();

	private readonly Vector RunningDirection = Vector.Create();

	private readonly Vector CurrentAnchor = Vector.Create();

	private readonly Vector InterpLocation = Vector.Create();

	private readonly int TickIntervalMs;

	private readonly float TickDeltaSeconds;

	private readonly int SettleDurationMs;

	private readonly float ArriveTolerance;

	private readonly float OneStepLen;

	private readonly float TimeoutMs;

	private readonly float Speed;

	private readonly double Distance;

	private EWorldMovePhase Phase;

	private int SettleElapsedMs;

	private double RunningAlpha;

	private TimerHandle? TickHandle;

	private TimerHandle? TimeoutHandle;

	private Action? UnregisterTimeStop;

	private bool Resolved;

	private readonly IWuWaGoWorldMoveDriverOptions Options;

	public bool PausedByTimeStop { get; set; }

	public WuWaGoWorldMoveDriver(IWuWaGoWorldMoveDriverOptions options)
	{
		Options = options;
		FromWorldPosition.DeepCopy(Options.FromWorldPosition);
		ToWorldPosition.DeepCopy(Options.ToWorldPosition);
		TickIntervalMs = Math.Max(1, Options.TickIntervalMs ?? 20);
		TickDeltaSeconds = (float)TickIntervalMs / 1000f;
		SettleDurationMs = Math.Max(0, Options.SettleDurationMs ?? 60);
		ArriveTolerance = Math.Max(0f, Options.ArriveTolerance ?? 5f);
		WorldDelta.Set(ToWorldPosition.X - FromWorldPosition.X, ToWorldPosition.Y - FromWorldPosition.Y, ToWorldPosition.Z - FromWorldPosition.Z);
		Distance = WorldDelta.Size();
		int num = Math.Max(1, Options.DurationMs ?? 300);
		float? speed = Options.Speed;
		Speed = ((speed.HasValue && speed.GetValueOrDefault() != 0f && Options.Speed > 0f) ? Options.Speed.Value : ((Distance <= 0.0) ? 0f : ((float)(Distance / (double)((float)num / 1000f)))));
		float num2 = Math.Max(0f, Options.EarlyStopStepRatio ?? 1f);
		OneStepLen = Math.Max(ArriveTolerance, Speed * TickDeltaSeconds * num2);
		double num3 = ((Speed > 0f) ? (Distance / (double)Speed * 1000.0) : ((double)num));
		TimeoutMs = (float)Math.Max(TickIntervalMs * 2, ((double?)Options.TimeoutMs) ?? (num3 * 1.5 + (double)SettleDurationMs));
	}

	[AsyncStateMachine(typeof(_003CRun_003Ed__38))]
	public UniTask<bool> Run()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRun_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRun_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PauseByTimeStop()
	{
		WuWaGoTimeStop.PauseTimerHandle(TickHandle);
		WuWaGoTimeStop.PauseTimerHandle(TimeoutHandle);
	}

	public void ResumeByTimeStop()
	{
		WuWaGoTimeStop.ResumeTimerHandle(TickHandle);
		WuWaGoTimeStop.ResumeTimerHandle(TimeoutHandle);
	}

	public void CancelByTimeStop(string reason)
	{
		Finish(applyFinalAlpha: false, completed: false);
	}

	private void CacheRuntimeTargets()
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		RuntimeTargets.Clear();
		foreach (IWuWaGoWorldMoveTarget target in Options.Targets)
		{
			if (target.Unit != null)
			{
				if (target.Unit.IsActorValid())
				{
					Nullable worldLocation = target.Unit.GetWorldLocation();
					if (worldLocation.HasValue)
					{
						Vector startLocation = Vector.Create((IVector)(object)(target.FromWorldPosition ?? Vector.Create((IVector)(object)worldLocation)));
						Vector targetLocation = Vector.Create((IVector)(object)(target.ToWorldPosition ?? Vector.Create((IVector)(object)worldLocation).Addition(WorldDelta, Vector.Create())));
						RuntimeTargets.Add(new MoveTargetRuntime
						{
							Unit = target.Unit,
							StartLocation = startLocation,
							TargetLocation = targetLocation
						});
					}
				}
			}
			else
			{
				AActor actor = target.Actor;
				if (actor != null && ((UnrealObject)actor).IsValid())
				{
					RuntimeTargets.Add(new MoveTargetRuntime
					{
						Actor = actor,
						StartLocation = Vector.Create((IVector)(object)(target.FromWorldPosition ?? Vector.Create((IVector)(object)actor.D_K2_GetActorLocation()))),
						TargetLocation = Vector.Create((IVector)(object)(target.ToWorldPosition ?? Vector.Create((IVector)(object)actor.D_K2_GetActorLocation()).Addition(WorldDelta, Vector.Create())))
					});
				}
			}
		}
	}

	private void OnTick(float delta)
	{
		Func<bool>? shouldAbort = Options.ShouldAbort;
		if (shouldAbort != null && shouldAbort())
		{
			Finish(applyFinalAlpha: false, completed: false);
			return;
		}
		if (!HasAnyValidTarget())
		{
			Finish();
			return;
		}
		switch (Phase)
		{
		case EWorldMovePhase.Running:
			TickRunning();
			break;
		case EWorldMovePhase.Settling:
			TickSettling();
			break;
		}
	}

	private void TickRunning()
	{
		RunningDirection.Set(ToWorldPosition.X - CurrentAnchor.X, ToWorldPosition.Y - CurrentAnchor.Y, ToWorldPosition.Z - CurrentAnchor.Z);
		if (RunningDirection.Size() <= (double)OneStepLen)
		{
			EnterSettle();
			return;
		}
		RunningDirection.Normalize(9.99999993922529E-09);
		CurrentAnchor.Set(CurrentAnchor.X + RunningDirection.X * (double)Speed * (double)TickDeltaSeconds, CurrentAnchor.Y + RunningDirection.Y * (double)Speed * (double)TickDeltaSeconds, CurrentAnchor.Z + RunningDirection.Z * (double)Speed * (double)TickDeltaSeconds);
		RunningAlpha = Math.Min(1.0, Vector.Dist(FromWorldPosition, CurrentAnchor) / Math.Max(Distance, 9.999999974752427E-07));
		ApplyAlpha((float)RunningAlpha);
		Options.Hooks?.OnRunning?.Invoke(RunningDirection);
	}

	private void EnterSettle()
	{
		Phase = EWorldMovePhase.Settling;
		SettleElapsedMs = 0;
		Options.Hooks?.OnEnterSettle?.Invoke();
	}

	private void TickSettling()
	{
		if (SettleDurationMs <= 0)
		{
			Finish();
			return;
		}
		SettleElapsedMs += TickIntervalMs;
		float num = Math.Min(1f, (float)SettleElapsedMs / (float)SettleDurationMs);
		double num2 = RunningAlpha + (1.0 - RunningAlpha) * (double)num;
		ApplyAlpha((float)num2);
		if (num >= 1f)
		{
			Finish();
		}
	}

	private void OnTimeout(float delta)
	{
		Func<bool>? shouldAbort = Options.ShouldAbort;
		bool flag = shouldAbort == null || !shouldAbort();
		Finish(flag, flag);
	}

	private void ApplyAlpha(float alpha)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		foreach (IMoveTargetRuntime runtimeTarget in RuntimeTargets)
		{
			if (runtimeTarget.Unit != null)
			{
				if (runtimeTarget.Unit.IsActorValid())
				{
					Vector.Lerp(runtimeTarget.StartLocation, runtimeTarget.TargetLocation, (double)alpha, InterpLocation);
					runtimeTarget.Unit.SetActorWorldLocation(InterpLocation);
				}
				continue;
			}
			AActor? actor = runtimeTarget.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				Vector.Lerp(runtimeTarget.StartLocation, runtimeTarget.TargetLocation, (double)alpha, InterpLocation);
				runtimeTarget.Actor.D_K2_SetActorLocation(InterpLocation.ToUeVector(false), false, ref WorldGlobal.SweepHitResult, false);
			}
		}
	}

	private bool HasAnyValidTarget()
	{
		return RuntimeTargets.Find((IMoveTargetRuntime target) =>
		{
			WuWaGoBaseUnit? unit = target.Unit;
			if (unit == null)
			{
				AActor? actor = target.Actor;
				if (actor == null)
				{
					return false;
				}
				return ((UnrealObject)actor).IsValid();
			}
			return unit.IsActorValid();
		}) != null;
	}

	private void Finish(bool applyFinalAlpha = true, bool completed = true)
	{
		if (Resolved)
		{
			return;
		}
		Resolved = true;
		UnregisterTimeStop?.Invoke();
		UnregisterTimeStop = null;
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
		if (HasAnyValidTarget())
		{
			if (applyFinalAlpha)
			{
				ApplyAlpha(1f);
			}
			else
			{
				ApplyAlpha(0f);
			}
		}
		Options.Hooks?.OnFinish?.Invoke();
		Done.SetResult(completed);
	}
}
