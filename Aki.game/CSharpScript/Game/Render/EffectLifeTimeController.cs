using System;

namespace CSharpScript.Game.Render;

public class EffectLifeTimeController
{
	protected EEffectLifeTimeType TypeInternal;

	protected float DefaultPassTime;

	protected float PassTimeInternal;

	protected float TotalPassTimeInternal;

	protected float StartTimeInternal = -1f;

	protected float LoopTimeInternal;

	protected float EndTimeInternal;

	protected float LoopTimeStamp;

	protected float LifeTimeStamp;

	protected EControllerState StateInternal;

	protected Func<bool>? ReadyToFinish;

	protected Action? FinishCallback;

	protected float ManualTarget;

	protected float ManualSpeed;

	public bool WillLoop;

	public bool WillEverPlay;

	public float LifeTime => LifeTimeStamp;

	public float PassTime => PassTimeInternal;

	public float TotalPassTime => TotalPassTimeInternal;

	public EControllerState State => StateInternal;

	public bool IsFinish => StateInternal == EControllerState.Finished;

	public EEffectLifeTimeType Type => TypeInternal;

	public void SetPassTimeManual(float target, float? speed = null)
	{
		ManualTarget = target;
		if (speed.HasValue)
		{
			ManualSpeed = speed.Value;
		}
	}

	public EffectLifeTimeController(float startTime, float loopTime, float endTime, EEffectLifeTimeType type, Action? finishCallback = null, Func<bool>? readyToFinish = null, float defaultManualTime = 0f, float defaultManualSpeed = 1f)
	{
		StateInternal = EControllerState.Constructor;
		if (type == EEffectLifeTimeType.Manual)
		{
			DefaultPassTime = defaultManualTime;
		}
		PassTimeInternal = 0f;
		TotalPassTimeInternal = 0f;
		TypeInternal = type;
		ReadyToFinish = readyToFinish;
		FinishCallback = finishCallback;
		ManualTarget = defaultManualTime;
		ManualSpeed = defaultManualSpeed;
		ReInit(startTime, loopTime, endTime);
	}

	public void Reset()
	{
		PassTimeInternal = DefaultPassTime;
		TotalPassTimeInternal = 0f;
	}

	public void JumpToEnd()
	{
		PassTimeInternal = LifeTimeStamp;
		TotalPassTimeInternal = LifeTimeStamp;
	}

	public void ReInit(float startTime, float loopTime, float endTime)
	{
		StartTimeInternal = startTime;
		LoopTimeInternal = loopTime;
		EndTimeInternal = endTime;
		LoopTimeStamp = startTime + loopTime;
		LifeTimeStamp = startTime + loopTime + endTime;
		CalcLoopBehavior();
	}

	public void SetType(EEffectLifeTimeType type)
	{
		TypeInternal = type;
		CalcLoopBehavior();
	}

	public bool LifeTimeCheck(float deltaSecond)
	{
		return false;
	}

	public void CalcLoopBehavior()
	{
		WillLoop = TypeInternal == EEffectLifeTimeType.AlwaysLoop || (TypeInternal == EEffectLifeTimeType.Auto && LoopTimeInternal > 0f);
		WillEverPlay = WillLoop || (TypeInternal == EEffectLifeTimeType.Auto && LifeTimeStamp <= 0f) || TypeInternal == EEffectLifeTimeType.Manual;
	}

	public void SetStateBuild()
	{
		StateInternal = EControllerState.Build;
	}

	public void SetStateInit()
	{
		StateInternal = EControllerState.Init;
	}

	public void Play()
	{
		if (StateInternal >= EControllerState.Constructor)
		{
			StateInternal = EControllerState.Playing;
			PassTimeInternal = DefaultPassTime;
			TotalPassTimeInternal = 0f;
		}
	}

	public void Update(float deltaSecond)
	{
		TotalPassTimeInternal += deltaSecond;
		if (TypeInternal == EEffectLifeTimeType.Manual)
		{
			if (StateInternal == EControllerState.Stopping)
			{
				PrepareFinish();
				return;
			}
			float num = Math.Min(deltaSecond * ManualSpeed, Math.Abs(ManualTarget - PassTimeInternal));
			SeekTo(PassTimeInternal + num * (float)Math.Sign(ManualTarget - PassTimeInternal));
		}
		else
		{
			SeekTo(PassTimeInternal + deltaSecond, triggerFinish: true);
		}
	}

	public void SeekTo(float time, bool triggerFinish = false)
	{
		PassTimeInternal = time;
		if (StateInternal == EControllerState.Playing && PassTimeInternal >= LoopTimeStamp && WillLoop)
		{
			MakeLoop();
		}
		if (triggerFinish && (!WillEverPlay || StateInternal >= EControllerState.Stopping) && PassTimeInternal >= LifeTimeStamp)
		{
			PrepareFinish();
		}
	}

	private void MakeLoop()
	{
		if (LoopTimeInternal <= 0.01f)
		{
			PassTimeInternal = StartTimeInternal;
		}
		else if (PassTimeInternal >= LoopTimeStamp + LoopTimeInternal)
		{
			float num = (PassTimeInternal - StartTimeInternal) % LoopTimeInternal;
			PassTimeInternal = StartTimeInternal + num;
		}
		else
		{
			PassTimeInternal -= LoopTimeInternal;
		}
	}

	public void Stop(bool immediately = false)
	{
		if (StateInternal < EControllerState.Stopping)
		{
			StateInternal = EControllerState.Stopping;
			if (immediately)
			{
				PassTimeInternal = LoopTimeStamp;
			}
		}
	}

	protected void PrepareFinish()
	{
		if (ReadyToFinish == null || ReadyToFinish())
		{
			StateInternal = EControllerState.Finished;
			FinishCallback?.Invoke();
		}
	}

	public void SetStateFinish()
	{
		StateInternal = EControllerState.Finished;
	}
}
