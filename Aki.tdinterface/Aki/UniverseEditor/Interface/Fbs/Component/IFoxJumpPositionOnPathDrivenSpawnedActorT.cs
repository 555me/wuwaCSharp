using Aki.UniverseEditor.Interface.Fbs.Shape;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFoxJumpPositionOnPathDrivenSpawnedActorT
{
	public EFoxJumpInteractPointRelationType Type { get; set; }

	public IVectorInfoT Offset { get; set; }

	public IVectorInfoT RaycastDestOffset { get; set; }

	public IFoxJumpShapeAndPointsParamsT BottomParams { get; set; }

	public int BottomRangeSplineEntityId { get; set; }

	public IFoxJumpShapeAndPointsParamsT TopParams { get; set; }

	public IBoxTriggerShapeT HollowShape { get; set; }

	public byte NullMask { get; set; }

	public IFoxJumpPositionOnPathDrivenSpawnedActorT()
	{
		Type = EFoxJumpInteractPointRelationType.ThisEntity;
		Offset = null;
		RaycastDestOffset = null;
		BottomParams = null;
		BottomRangeSplineEntityId = 0;
		TopParams = null;
		HollowShape = null;
		NullMask = 0;
	}
}
