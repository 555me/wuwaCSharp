using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFoxJumpPositionOnThisEntityT
{
	public EFoxJumpInteractPointRelationType Type { get; set; }

	public IVectorInfoT Offset { get; set; }

	public IVectorInfoT RaycastDestOffset { get; set; }

	public int SplineEntityId { get; set; }

	public byte NullMask { get; set; }

	public IFoxJumpPositionOnThisEntityT()
	{
		Type = EFoxJumpInteractPointRelationType.ThisEntity;
		Offset = null;
		RaycastDestOffset = null;
		SplineEntityId = 0;
		NullMask = 0;
	}
}
