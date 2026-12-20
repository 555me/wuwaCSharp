using System;

namespace CSharpScript.Core.GameBudgetAllocator;

public sealed class FrameLoadGate
{
	private const int WindowFrameCount = 10;

	private const float EnterRatio = 1.5f;

	private const float ExitRatio = 1.2f;

	private readonly float[] WorkSamplesMs = new float[10];

	private double WorkSumMs;

	private int SampleCount;

	private int NextSampleIndex;

	private int ObservedFps;

	public bool AllowOptionalWork { get; private set; } = true;

	public void Reset()
	{
		Array.Clear(WorkSamplesMs, 0, WorkSamplesMs.Length);
		WorkSumMs = 0.0;
		SampleCount = 0;
		NextSampleIndex = 0;
		AllowOptionalWork = true;
	}

	public void ApplyBucketAllowance(bool allowHighLoad)
	{
		if (!allowHighLoad)
		{
			AllowOptionalWork = true;
		}
	}

	public void Update(bool loading, int fps, bool valid, float intervalMs, float workMs, bool allowHighLoad = true)
	{
		if (ObservedFps != fps)
		{
			Reset();
			ObservedFps = fps;
		}
		if (loading)
		{
			return;
		}
		if (!valid || fps <= 0 || !float.IsFinite(intervalMs) || intervalMs <= 0f || !float.IsFinite(workMs) || workMs < 0f)
		{
			Reset();
			return;
		}
		if (SampleCount == 10)
		{
			WorkSumMs -= WorkSamplesMs[NextSampleIndex];
		}
		else
		{
			SampleCount++;
		}
		WorkSamplesMs[NextSampleIndex] = workMs;
		WorkSumMs += workMs;
		NextSampleIndex = (NextSampleIndex + 1) % 10;
		ApplyBucketAllowance(allowHighLoad);
		if (allowHighLoad)
		{
			double num = WorkSumMs / (double)SampleCount / (1000.0 / (double)fps);
			if (AllowOptionalWork && num >= 1.5)
			{
				AllowOptionalWork = false;
			}
			else if (!AllowOptionalWork && num <= 1.2000000476837158)
			{
				AllowOptionalWork = true;
			}
		}
	}
}
