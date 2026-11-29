using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFoxJumpInteractPointRelationTypeT
{
	public EFoxJumpInteractPointRelationType Type { get; set; }

	public IVectorInfoT Offset { get; set; }

	public IVectorInfoT RaycastDestOffset { get; set; }

	public IFoxJumpInteractPointRelationTypeT()
	{
		Type = EFoxJumpInteractPointRelationType.ThisEntity;
		Offset = null;
		RaycastDestOffset = null;
	}
}
