namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarPercentMachinePro
{
	private float TargetPercent;

	private float CurPercent;

	private float Duration = 100f;

	private float Speed;

	public void Init(float percent, float duration = 100f)
	{
		CurPercent = percent;
		TargetPercent = percent;
		Duration = duration;
	}

	public void SetTargetPercent(float percent, bool isForced = false)
	{
		if (isForced)
		{
			CurPercent = percent;
			TargetPercent = percent;
			Speed = 0f;
		}
		if (percent != TargetPercent)
		{
			TargetPercent = percent;
			if (Duration <= 0f)
			{
				CurPercent = TargetPercent;
				Speed = 0f;
			}
			else
			{
				Speed = (TargetPercent - CurPercent) / Duration;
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

	public float GetTargetPercent()
	{
		return TargetPercent;
	}
}
