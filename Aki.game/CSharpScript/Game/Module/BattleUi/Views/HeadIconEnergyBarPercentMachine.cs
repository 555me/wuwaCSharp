using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HeadIconEnergyBarPercentMachine
{
	private float TargetPercent;

	private float CurPercent;

	private float Speed;

	private float WaitTimeWhenGrow;

	private float GrowTime;

	private float CountDown;

	private Action<float, float>? TargetPercentChanged;

	public void SetWaitTimeWhenGrow(float timeInMs)
	{
		WaitTimeWhenGrow = timeInMs;
	}

	public void Init(float percent, float waitTimeWhenGrow, float growTime = 100f, Action<float, float>? targetPercentChanged = null)
	{
		CurPercent = percent;
		TargetPercent = percent;
		WaitTimeWhenGrow = waitTimeWhenGrow;
		GrowTime = growTime;
		TargetPercentChanged = targetPercentChanged;
	}

	public void SetTargetPercent(float percent)
	{
		if (percent == TargetPercent)
		{
			return;
		}
		float targetPercent = TargetPercent;
		if (percent > TargetPercent)
		{
			if (CurPercent >= TargetPercent)
			{
				CountDown = WaitTimeWhenGrow;
			}
			TargetPercent = percent;
			CurPercent = Math.Min(CurPercent, percent);
			Speed = (percent - CurPercent) / GrowTime;
			TargetPercentChanged?.Invoke(TargetPercent, targetPercent);
		}
		else
		{
			TargetPercent = percent;
			CurPercent = percent;
			Speed = 0f;
			TargetPercentChanged?.Invoke(TargetPercent, targetPercent);
		}
	}

	public bool Update(float delta)
	{
		if (Speed == 0f)
		{
			return false;
		}
		if (CountDown > 0f)
		{
			CountDown -= delta;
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
