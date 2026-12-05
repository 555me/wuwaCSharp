namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IQteHourglassConfigT
{
	public int QteId { get; set; }

	public float TrailTime { get; set; }

	public string TrailCurveX { get; set; }

	public string TrailCurveY { get; set; }

	public IQteHourglassConfigT()
	{
		QteId = 0;
		TrailTime = 0f;
		TrailCurveX = null;
		TrailCurveY = null;
	}
}
