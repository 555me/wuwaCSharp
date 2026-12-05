public class CubicCurveWithStartSlope : CurveBase
{
	private readonly float A;

	private readonly float B;

	private readonly float C = 1f;

	public CubicCurveWithStartSlope(params float[] @params)
	{
		if (@params[0] <= 0f)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)6, "三阶曲线配置的Slope不合法，必须大于0。自动修复为1", ("StartSlope", (object)@params[0]));
			A = 0f;
			B = 0f;
			C = 1f;
		}
		else
		{
			A = @params[0] + 1f / @params[0] - 2f;
			B = 3f - 2f * @params[0] - 1f / @params[0];
			C = @params[0];
		}
	}

	public override float GetCurrentValueInternal(float key)
	{
		return ((A * key + B) * key + C) * key;
	}
}
