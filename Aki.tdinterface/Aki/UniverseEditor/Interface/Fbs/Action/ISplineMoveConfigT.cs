namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISplineMoveConfigT
{
	public ESplineMoveConfigType Type { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public int SplineEntityId { get; set; }

	public ISplineMoveConfigT()
	{
		Type = ESplineMoveConfigType.Open;
		Target = null;
		SplineEntityId = 0;
	}
}
