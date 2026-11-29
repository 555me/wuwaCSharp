namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITraceSplineT
{
	public string EffectPath { get; set; }

	public int Duration { get; set; }

	public int SplineEntityId { get; set; }

	public ITraceSplineT()
	{
		EffectPath = null;
		Duration = 0;
		SplineEntityId = 0;
	}
}
