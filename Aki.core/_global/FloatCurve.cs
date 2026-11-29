using UnrealEngine;

public class FloatCurve : CurveBase
{
	private readonly UCurveFloat? CurveFloat;

	public FloatCurve(UCurveFloat floatCurve)
	{
		CurveFloat = floatCurve;
	}

	public override float GetCurrentValueInternal(float key)
	{
		return CurveFloat.GetFloatValue(key);
	}

	public float GetCurrentValueByTime(float time)
	{
		return CurveFloat.GetFloatValue(time);
	}
}
