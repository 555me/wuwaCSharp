public class SquaredCurve : CurveBase
{
	private readonly float A;

	private readonly float B = 1f;

	public SquaredCurve(params float[] @params)
	{
		if (@params[0] < 0f || @params[0] > 2f)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)6, "二阶曲线配置的Slope不合法，必须大于等于0小于等于2。自动修复为1", ("StartSlope", (object)@params[0]));
			A = 0f;
			B = 1f;
		}
		else
		{
			A = 1f - @params[0];
			B = @params[0];
		}
	}

	public override float GetCurrentValueInternal(float key)
	{
		return (A * key + B) * key;
	}
}
