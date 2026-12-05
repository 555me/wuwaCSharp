using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarPercentMachine
{
	private const int DURATION = 100;

	private float TargetPercent;

	private float CurPercent;

	private float Speed;

	public void Init(float percent)
	{
		CurPercent = percent;
		TargetPercent = percent;
	}

	public void SetTargetPercent(float percent)
	{
		if (percent != TargetPercent)
		{
			if (percent > TargetPercent)
			{
				TargetPercent = percent;
				CurPercent = Math.Min(CurPercent, percent);
				Speed = (percent - CurPercent) / 100f;
			}
			else
			{
				TargetPercent = percent;
				CurPercent = percent;
				Speed = 0f;
			}
		}
	}

	public bool Update(float delta)
	{
		if (Speed == 0f)
		{
			return false;
		}
		CurPercent += Speed * delta;
		if (CurPercent >= TargetPercent)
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

	public float GetTargetPercent()
	{
		return TargetPercent;
	}
}
