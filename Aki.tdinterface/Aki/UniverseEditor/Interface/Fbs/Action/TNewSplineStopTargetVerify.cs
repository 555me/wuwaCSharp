using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TNewSplineStopTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TNewSplineStopTarget)typeId switch
		{
			TNewSplineStopTarget.INpcNewSplineStopTarget => INpcNewSplineStopTargetVerify.Verify(verifier, tablePos), 
			TNewSplineStopTarget.IPlayerNewSplineStopTarget => IPlayerNewSplineStopTargetVerify.Verify(verifier, tablePos), 
			TNewSplineStopTarget.ISceneNewItemSplineStopTarget => ISceneNewItemSplineStopTargetVerify.Verify(verifier, tablePos), 
			TNewSplineStopTarget.IVehicleNewSplineStopTarget => IVehicleNewSplineStopTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
