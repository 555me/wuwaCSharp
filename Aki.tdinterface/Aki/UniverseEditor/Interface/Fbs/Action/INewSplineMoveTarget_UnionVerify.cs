using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class INewSplineMoveTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INewSplineMoveTarget_Union)typeId switch
		{
			INewSplineMoveTarget_Union.INewSplineMoveTarget => INewSplineMoveTargetVerify.Verify(verifier, tablePos), 
			INewSplineMoveTarget_Union.IPlayerNewSplineMoveTarget => IPlayerNewSplineMoveTargetVerify.Verify(verifier, tablePos), 
			INewSplineMoveTarget_Union.INpcNewSplineMoveTarget => INpcNewSplineMoveTargetVerify.Verify(verifier, tablePos), 
			INewSplineMoveTarget_Union.ISceneItemNewSplineMoveTarget => ISceneItemNewSplineMoveTargetVerify.Verify(verifier, tablePos), 
			INewSplineMoveTarget_Union.IVehicleNewSplineMoveTarget => IVehicleNewSplineMoveTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
