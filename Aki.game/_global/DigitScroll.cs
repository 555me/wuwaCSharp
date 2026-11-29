public class DigitScroll
{
	public float Current;

	public float Target;

	public float Speed;

	public float Duration = 1000f;

	public void Init(float current, float target, float duration)
	{
		Current = current;
		Target = target;
		Duration = duration;
	}

	public float Tick(float delta)
	{
		if (Speed != 0f)
		{
			Current += Speed * delta;
			if (Current >= Target == Speed > 0f)
			{
				Current = Target;
				Speed = 0f;
			}
		}
		return Current;
	}

	public float SetTarget(float target)
	{
		if (Target == target)
		{
			return 0f;
		}
		Target = target;
		float num = target - Current;
		Speed = num / Duration;
		return num;
	}

	public void Reset(float target)
	{
		Current = target;
		Target = target;
		Speed = 0f;
	}

	public bool IsFinished()
	{
		return Speed == 0f;
	}
}
