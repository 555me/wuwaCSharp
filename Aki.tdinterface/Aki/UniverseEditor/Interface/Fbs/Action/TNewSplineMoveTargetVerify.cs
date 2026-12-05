using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TNewSplineMoveTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TNewSplineMoveTarget)typeId switch
		{
			TNewSplineMoveTarget.INpcNewSplineMoveTarget => INpcNewSplineMoveTargetVerify.Verify(verifier, tablePos), 
			TNewSplineMoveTarget.IPlayerNewSplineMoveTarget => IPlayerNewSplineMoveTargetVerify.Verify(verifier, tablePos), 
			TNewSplineMoveTarget.ISceneItemNewSplineMoveTarget => ISceneItemNewSplineMoveTargetVerify.Verify(verifier, tablePos), 
			TNewSplineMoveTarget.IVehicleNewSplineMoveTarget => IVehicleNewSplineMoveTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
