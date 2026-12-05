namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPerformerAiSplineMoveT
{
	public int SplineEntityId { get; set; }

	public byte NullMask { get; set; }

	public IPerformerAiSplineMoveT()
	{
		SplineEntityId = 0;
		NullMask = 0;
	}
}
