namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenTraceSplineT
{
	public ETraceSplineOptionType Type { get; set; }

	public int SplineEntityId { get; set; }

	public float Duration { get; set; }

	public IOpenTraceSplineT()
	{
		Type = ETraceSplineOptionType.Open;
		SplineEntityId = 0;
		Duration = 0f;
	}
}
