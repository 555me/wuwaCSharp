namespace CSharpScript.Game.Module.BattleUi.Views;

public class FallDownPercentMachine
{
	private const float DURATION = 100f;

	private float TargetPercent;

	private float CurPercent;

	private float Speed;

	public void SetTargetPercent(float percent)
	{
		if (percent != TargetPercent)
		{
			if (percent > TargetPercent && percent < 1f)
			{
				TargetPercent = percent;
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
}
