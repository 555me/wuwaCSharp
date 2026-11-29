namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetFocusConfigT
{
	public float FadeInTime { get; set; }

	public IBaseCurveT FadeInCurve { get; set; }

	public IResetFocusConfigT()
	{
		FadeInTime = 0f;
		FadeInCurve = null;
	}
}
