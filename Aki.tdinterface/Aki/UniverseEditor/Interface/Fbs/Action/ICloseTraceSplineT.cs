namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICloseTraceSplineT
{
	public ETraceSplineOptionType Type { get; set; }

	public int SplineEntityId { get; set; }

	public ICloseTraceSplineT()
	{
		Type = ETraceSplineOptionType.Open;
		SplineEntityId = 0;
	}
}
