namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenSplineMoveT
{
	public ESplineMoveConfigType Type { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public int SplineEntityId { get; set; }

	public TSplineMovePatternUnion Pattern { get; set; }

	public IOpenSplineMoveT()
	{
		Type = ESplineMoveConfigType.Open;
		Target = null;
		SplineEntityId = 0;
		Pattern = null;
	}
}
