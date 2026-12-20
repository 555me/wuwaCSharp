using System;

namespace CSharpScript.Core.GameBudgetAllocator;

public sealed class NetOnceEntityAllowance
{
	private double SmoothedWorkMs;

	private float LastAllowanceMs = 0.5f;

	private int ObservedFps;

	private bool ResetPending = true;

	public void Reset()
	{
		SmoothedWorkMs = 0.0;
		ResetPending = true;
	}

	public float Calculate(float intervalMs, float workMs, int fps)
	{
		if (ObservedFps != fps)
		{
			Reset();
		}
		ObservedFps = fps;
		double num = (double)intervalMs / 1000.0;
		double num2 = 1.0 - Math.Exp((0.0 - num) / 0.1);
		SmoothedWorkMs = (ResetPending ? ((double)workMs) : (SmoothedWorkMs + num2 * ((double)workMs - SmoothedWorkMs)));
		double num3 = Math.Max(SmoothedWorkMs, workMs);
		double num4 = Math.Clamp(1000.0 / (double)fps - num3 - 0.25, 0.3, 1.5);
		LastAllowanceMs = (float)(ResetPending ? Math.Min(0.5, num4) : Math.Min(num4, (double)LastAllowanceMs + 2.0 * num));
		ResetPending = false;
		return LastAllowanceMs;
	}
}
