public class TimeLimit
{
	private double CurrentCostMicroSecond;

	private long TimeLimitMicroSecond;

	private bool Enabled = true;

	public double CurrentCost => CurrentCostMicroSecond;

	public long Limit
	{
		get
		{
			return TimeLimitMicroSecond;
		}
		set
		{
			TimeLimitMicroSecond = value;
		}
	}

	public TimeLimit(long? microSecond = null)
	{
		if (microSecond.HasValue)
		{
			TimeLimitMicroSecond = microSecond.Value;
		}
	}

	public void SetEnable(bool enabled)
	{
		Enabled = enabled;
	}

	public void ResetCost()
	{
		CurrentCostMicroSecond = 0.0;
	}

	public void AddCost(double newCostMicroSecond)
	{
		CurrentCostMicroSecond += newCostMicroSecond;
	}

	public bool IsTimeLimitExceeded()
	{
		if (Enabled && TimeLimitMicroSecond > 0)
		{
			return CurrentCostMicroSecond >= (double)TimeLimitMicroSecond;
		}
		return false;
	}
}
