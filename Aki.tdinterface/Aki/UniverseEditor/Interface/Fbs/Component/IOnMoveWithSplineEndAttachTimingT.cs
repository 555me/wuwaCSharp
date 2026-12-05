namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IOnMoveWithSplineEndAttachTimingT
{
	public EAttachTimingType Type { get; set; }

	public int SplineEntityId { get; set; }

	public IOnMoveWithSplineEndAttachTimingT()
	{
		Type = EAttachTimingType.Default;
		SplineEntityId = 0;
	}
}
