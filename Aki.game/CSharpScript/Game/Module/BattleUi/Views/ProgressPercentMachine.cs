using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

internal class ProgressPercentMachine
{
	private float TargetPercent;

	private float CurPercent;

	private float Speed;

	private float Duration = 1f;

	public void SetDuration(float duration)
	{
		Duration = MathF.Max(duration, 1E-08f);
	}

	public void SetCurrentPercent(float percent)
	{
		CurPercent = percent;
	}

	public void SetTargetPercent(float percent)
	{
		if (percent != TargetPercent)
		{
			if (percent > TargetPercent && percent < 1f)
			{
				TargetPercent = percent;
				Speed = (percent - CurPercent) / Duration;
			}
			else
			{
				TargetPercent = percent;
				CurPercent = percent;
				Speed = 0f;
			}
		}
	}

	public void UpdateSpeed(bool check = false)
	{
		Speed = (TargetPercent - CurPercent) / Duration;
		if (check && Speed == 0f)
		{
			Speed = Duration * 0.1f;
		}
	}

	public bool Update(float delta)
	{
		if (Speed == 0f)
		{
			return false;
		}
		CurPercent += Speed * delta;
		if (Speed > 0f)
		{
			if (CurPercent >= TargetPercent)
			{
				CurPercent = TargetPercent;
				Speed = 0f;
			}
		}
		else if (CurPercent <= TargetPercent)
		{
			CurPercent = TargetPercent;
			Speed = 0f;
		}
		return true;
	}

	public float GetCurPercent()
	{
		return CurPercent;
	}
}
