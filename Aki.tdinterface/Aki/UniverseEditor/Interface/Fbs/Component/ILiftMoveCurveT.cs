namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILiftMoveCurveT
{
	public string Curve { get; set; }

	public float Time { get; set; }

	public ILiftMoveCurveT()
	{
		Curve = null;
		Time = 0f;
	}
}
