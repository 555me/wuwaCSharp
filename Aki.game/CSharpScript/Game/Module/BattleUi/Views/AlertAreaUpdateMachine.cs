using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class AlertAreaUpdateMachine
{
	private const int BAR_ANI_DURATION = 500;

	private float BarTargetPercent;

	private float BarCurPercent;

	private float BarProgressSpeed;

	private int ProgressDir;

	public void Init(float percent)
	{
		BarCurPercent = percent;
		BarTargetPercent = percent;
	}

	public bool Update(float delta)
	{
		return UpdateBarData(delta);
	}

	public void ChangeTargetPercent(float newTargetPercent)
	{
		if (newTargetPercent != BarTargetPercent)
		{
			if (newTargetPercent > BarTargetPercent)
			{
				BarCurPercent = Math.Min(BarCurPercent, BarTargetPercent);
			}
			else
			{
				BarCurPercent = Math.Max(BarCurPercent, BarTargetPercent);
			}
			BarTargetPercent = newTargetPercent;
			BarProgressSpeed = (newTargetPercent - BarCurPercent) / 500f;
			ProgressDir = Math.Sign(BarProgressSpeed);
		}
	}

	private bool UpdateBarData(float delta)
	{
		if (BarProgressSpeed == 0f)
		{
			return false;
		}
		BarCurPercent += BarProgressSpeed * delta;
		if ((BarProgressSpeed > 0f && BarCurPercent >= BarTargetPercent) || (BarProgressSpeed < 0f && BarCurPercent <= BarTargetPercent))
		{
			BarCurPercent = BarTargetPercent;
			BarProgressSpeed = 0f;
		}
		return true;
	}

	public float GetBarCurPercent()
	{
		return BarCurPercent;
	}

	public float GetBarTargetPercent()
	{
		return BarTargetPercent;
	}

	public int GetProgressDir()
	{
		return ProgressDir;
	}
}
