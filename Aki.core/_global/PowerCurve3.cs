using System;

public class PowerCurve3 : CurveBase
{
	private readonly float N;

	public PowerCurve3(params float[] @params)
	{
		if (@params[0] < 0f)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)6, "幂函数N值不合法，自动修复为0", ("StartSlope", (object)@params[0]));
			N = 0f;
		}
		else
		{
			N = @params[0];
		}
	}

	public override float GetCurrentValueInternal(float key)
	{
		return (float)Math.Pow(key, N);
	}
}
