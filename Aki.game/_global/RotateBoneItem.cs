public class RotateBoneItem
{
	private float StartAlpha;

	private float EndAlpha = 1f;

	private CurveBase Curve = (CurveBase)(object)CurveUtils.DefaultCubic;

	public void Set(float startAlpha, float endAlpha, CurveBase curve = null)
	{
		StartAlpha = startAlpha;
		EndAlpha = endAlpha;
		Curve = (CurveBase)(((object)curve) ?? ((object)CurveUtils.DefaultCubic));
	}

	public float GetBoneAlpha(float time)
	{
		return MathUtils.Instance.Lerp(StartAlpha, EndAlpha, Curve.GetCurrentValue(time));
	}
}
