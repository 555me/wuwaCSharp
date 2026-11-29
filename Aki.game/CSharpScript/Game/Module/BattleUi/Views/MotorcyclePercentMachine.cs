namespace CSharpScript.Game.Module.BattleUi.Views;

public class MotorcyclePercentMachine
{
	private const int DURATION = 100;

	private float TargetPercent;

	private float CurPercent;

	private float Speed;

	public float Duration = 100f;

	public void Init(float percent, float? duration = null)
	{
		CurPercent = percent;
		TargetPercent = percent;
		if (duration.HasValue)
		{
			Duration = duration.Value;
			Speed = 0f;
		}
	}

	public void SetTargetPercent(float percent)
	{
		if (percent != TargetPercent)
		{
			TargetPercent = percent;
			Speed = (percent - CurPercent) / Duration;
		}
	}

	public bool Update(float delta)
	{
		if (Speed == 0f)
		{
			return false;
		}
		if (Speed > 0f)
		{
			CurPercent += Speed * delta;
			if (CurPercent >= TargetPercent)
			{
				CurPercent = TargetPercent;
				Speed = 0f;
			}
		}
		else
		{
			CurPercent += Speed * delta;
			if (CurPercent <= TargetPercent)
			{
				CurPercent = TargetPercent;
				Speed = 0f;
			}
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
