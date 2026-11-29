public class TsFloatRange
{
	public readonly bool Exclusive;

	public readonly float Min;

	public readonly float Max;

	public TsFloatRange(bool exclusive, float min, float max)
	{
		Exclusive = exclusive;
		Min = min;
		Max = max;
	}

	public bool InRange(float v)
	{
		if (Exclusive)
		{
			if (v > Min)
			{
				return v < Max;
			}
			return false;
		}
		if (v >= Min)
		{
			return v <= Max;
		}
		return false;
	}
}
