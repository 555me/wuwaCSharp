using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPathDrivenActorMoveBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPathDrivenActorMoveBase_Union)typeId switch
		{
			IPathDrivenActorMoveBase_Union.IPathDrivenActorMoveBase => IPathDrivenActorMoveBaseVerify.Verify(verifier, tablePos), 
			IPathDrivenActorMoveBase_Union.IPathDrivenActorSplineMove => IPathDrivenActorSplineMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
