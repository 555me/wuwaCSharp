namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICloseSplineMoveT
{
	public ESplineMoveConfigType Type { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public int SplineEntityId { get; set; }

	public ICloseSplineMoveT()
	{
		Type = ESplineMoveConfigType.Open;
		Target = null;
		SplineEntityId = 0;
	}
}
