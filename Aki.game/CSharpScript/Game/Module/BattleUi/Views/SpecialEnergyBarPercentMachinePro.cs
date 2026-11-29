namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarPercentMachinePro
{
	public float Duration = 100f;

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
