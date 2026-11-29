internal class RotateToPlayerParam
{
	public float NowTime;

	public float TotalDurationReciprocal;

	public RotateToPlayerParam(float total)
	{
		NowTime = 0f;
		TotalDurationReciprocal = 1f / total;
	}

	public void Update(float now, float total)
	{
		NowTime = now;
		TotalDurationReciprocal = 1f / total;
	}
}
