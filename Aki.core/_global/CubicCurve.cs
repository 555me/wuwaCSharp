public class CubicCurve : CurveBase
{
	private readonly float A;

	private readonly float B;

	private readonly float C = 1f;

	public CubicCurve(params float[] @params)
	{
		A = -2f * (1f - @params[0]);
		B = 3f * (1f - @params[0]);
		C = @params[0];
	}

	public override float GetCurrentValueInternal(float key)
	{
		return ((A * key + B) * key + C) * key;
	}
}
