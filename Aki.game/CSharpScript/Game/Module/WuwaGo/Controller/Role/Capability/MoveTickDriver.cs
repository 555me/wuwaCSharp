using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.Role.Capability;

internal class MoveTickDriver : IWuWaGoTimeStopParticipant
{
	private enum EPhase
	{
		Running,
		Settling
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRun_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MoveTickDriver _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected Obj, but got Unknown
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoveTickDriver moveTickDriver = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					moveTickDriver.WriteMonsterMoveState((ECharMoveStateType)4);
					moveTickDriver.TickHandle = TimerSystem.Instance.Forever((TTimerAction)moveTickDriver.OnTick, 20f, 1f, (Stat)null, "WuWaGo.MoveCapability.Tick", true);
					moveTickDriver.TimeoutHandle = TimerSystem.Instance.Delay((TTimerAction)moveTickDriver.OnTimeout, moveTickDriver.TimeoutMs, (Stat)null, "WuWaGo.MoveCapability.Timeout", true, 1f);
					moveTickDriver.UnregisterTimeStop = WuWaGoTimeStop.Register(moveTickDriver);
					val = moveTickDriver.Done.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRun_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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

	private const int ARRIVE_TOLERANCE = 5;

	private const int TICK_INTERVAL_MS = 20;

	private const float TICK_DELTA_SECONDS = 0.02f;

	private const float EARLY_STOP_STEP_RATIO = 1f;

	private const int SETTLE_DURATION_MS = 60;

	private const string TIMER_NAME_TICK = "WuWaGo.MoveCapability.Tick";

	private const string TIMER_NAME_TIMEOUT = "WuWaGo.MoveCapability.Timeout";

	private readonly CustomPromise<bool> Done = new CustomPromise<bool>();

	private readonly Vector TickDir = Vector.Create();

	private readonly Vector StepTarget = Vector.Create();

	private readonly Vector SettleStart = Vector.Create();

	private readonly Vector SettlePos = Vector.Create();

	private readonly float OneStepLen;

	private EPhase Phase;

	private float SettleElapsedMs;

	private TimerHandle? TickHandle;

	private TimerHandle? TimeoutHandle;

	private Action? UnregisterTimeStop;

	private bool Resolved;

	private readonly WuWaGoRole Role;

	private readonly Vector TargetLocation;

	private readonly float Speed;

	private readonly float TimeoutMs;

	public bool PausedByTimeStop { get; set; }

	public MoveTickDriver(WuWaGoRole role, Vector targetLocation, float speed, float timeoutMs)
	{
		Role = role;
		TargetLocation = targetLocation;
		Speed = speed;
		TimeoutMs = timeoutMs;
		OneStepLen = Math.Max(5f, Speed * 0.02f * 1f);
	}

	[AsyncStateMachine(typeof(_003CRun_003Ed__29))]
	public UniTask<bool> Run()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRun_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRun_003Ed__29>(ref obj);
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
		Finish(completed: false);
	}

	private void OnTick(float delta)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Nullable worldLocation = Role.GetWorldLocation();
		if (!worldLocation.HasValue)
		{
			Finish(completed: false);
			return;
		}
		FVectorDouble value = worldLocation.Value;
		switch (Phase)
		{
		case EPhase.Running:
			TickRunning(value);
			break;
		case EPhase.Settling:
			TickSettling();
			break;
		}
	}

	private void TickRunning(FVectorDouble current)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		TickDir.Set(TargetLocation.X - current.X, TargetLocation.Y - current.Y, 0.0);
		if (TickDir.Size() <= (double)OneStepLen)
		{
			EnterSettle(current);
			return;
		}
		TickDir.Normalize(9.99999993922529E-09);
		double num = TickDir.X * (double)Speed * 0.019999999552965164;
		double num2 = TickDir.Y * (double)Speed * 0.019999999552965164;
		StepTarget.Set(current.X + num, current.Y + num2, current.Z);
		Role.SetActorWorldLocation(StepTarget);
		WriteMonsterInputDirect(TickDir.ToUeVectorOld());
	}

	private void EnterSettle(FVectorDouble current)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Phase = EPhase.Settling;
		SettleElapsedMs = 0f;
		SettleStart.Set(current.X, current.Y, current.Z);
		WriteMonsterInputDirect(Vector.ZeroVector);
		WriteMonsterMoveState((ECharMoveStateType)1);
	}

	private void TickSettling()
	{
		SettleElapsedMs += 20f;
		float num = Math.Min(1f, SettleElapsedMs / 60f);
		Vector.Lerp(SettleStart, TargetLocation, (double)num, SettlePos);
		Role.SetActorWorldLocation(SettlePos);
		if (num >= 1f)
		{
			Finish();
		}
	}

	private void OnTimeout(float delta)
	{
		Log.Instance.Warn((ELogModule)351, (ELogAuthor)19, "MoveCapability：移动超时兜底，直接吸附目标格", new ReadOnlySpan<(string, object)>(("actor", (object)Role.GetActorName())));
		Finish();
	}

	private void Finish(bool completed = true)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (!Resolved)
		{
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
			if (Role.IsActorValid())
			{
				WriteMonsterInputDirect(Vector.ZeroVector);
				WriteMonsterMoveState((ECharMoveStateType)1);
			}
			Done.SetResult(completed);
		}
	}

	private UAbpLogicParams? GetMonsterLogicParams()
	{
		UKuroAnimInstanceChar? animInstance = Role.GetAnimInstance();
		if (animInstance == null)
		{
			return null;
		}
		return animInstance.LogicParams;
	}

	private void WriteMonsterInputDirect(FVector worldDir)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UAbpLogicParams monsterLogicParams = GetMonsterLogicParams();
		if (monsterLogicParams != null)
		{
			monsterLogicParams.InputDirectRef = worldDir;
		}
	}

	private void WriteMonsterMoveState(ECharMoveStateType state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UAbpLogicParams monsterLogicParams = GetMonsterLogicParams();
		if (monsterLogicParams != null)
		{
			monsterLogicParams.CharMoveStateRef = state;
			monsterLogicParams.CharPositionStateRef = (ECharPositionStateType)0;
		}
	}
}
