public abstract class CurveBase
{
	public CurveBase(params float[] @params)
	{
	}

	public float GetCurrentValue(float key)
	{
		return GetCurrentValueInternal(MathUtils.Instance.Clamp(key, 0f, 1f));
	}

	public virtual float GetCurrentValueInternal(float key)
	{
		return 0f;
	}

	public float GetOffsetValue(float key, float delta)
	{
		return GetCurrentValue(key + delta) - GetCurrentValue(key);
	}

	public float GetOffsetRate(float key, float delta)
	{
		if (key >= 1f)
		{
			return 1f;
		}
		float currentValue = GetCurrentValue(key);
		return (GetCurrentValue(key + delta) - currentValue) / (1f - currentValue);
	}
}
