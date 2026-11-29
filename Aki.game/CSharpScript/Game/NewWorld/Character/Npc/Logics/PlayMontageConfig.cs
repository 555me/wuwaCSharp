using System;

namespace CSharpScript.Game.NewWorld.Character.Npc.Logics;

public class PlayMontageConfig
{
	private const int SECOND_TO_MILLISECOND = 1000;

	public double PlayMontageTime;

	public double OncePlayTime;

	public bool IsInfiniteLoop;

	public bool IsPlayLoop;

	private readonly double LoopDuration;

	private readonly int RepeatTimes;

	public PlayMontageConfig(int times = 0, double duration = 0.0, bool playLoop = false, bool infinite = false)
	{
		RepeatTimes = times;
		LoopDuration = duration;
		IsPlayLoop = playLoop || LoopDuration != 0.0;
		IsInfiniteLoop = infinite || LoopDuration < 0.0 || RepeatTimes < 0;
	}

	public void CalculatePlayTime(double onceTime)
	{
		OncePlayTime = onceTime;
		ref double playMontageTime = ref PlayMontageTime;
		double num;
		if (LoopDuration != 0.0 && LoopDuration > 0.0)
		{
			num = LoopDuration * 1000.0;
		}
		else
		{
			num = ((RepeatTimes != 0 && RepeatTimes > 0) ? ((double)RepeatTimes * onceTime) : onceTime);
		}
		playMontageTime = num;
		if (!IsInfiniteLoop)
		{
			if (PlayMontageTime < 20.0)
			{
				PlayMontageTime = Math.Max(onceTime, 20.0);
			}
			if (PlayMontageTime > 180000.0)
			{
				IsInfiniteLoop = true;
			}
		}
	}
}
