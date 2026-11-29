using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class INewSplineStopTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INewSplineStopTarget_Union)typeId switch
		{
			INewSplineStopTarget_Union.INewSplineStopTarget => INewSplineStopTargetVerify.Verify(verifier, tablePos), 
			INewSplineStopTarget_Union.INpcNewSplineStopTarget => INpcNewSplineStopTargetVerify.Verify(verifier, tablePos), 
			INewSplineStopTarget_Union.ISceneNewItemSplineStopTarget => ISceneNewItemSplineStopTargetVerify.Verify(verifier, tablePos), 
			INewSplineStopTarget_Union.IPlayerNewSplineStopTarget => IPlayerNewSplineStopTargetVerify.Verify(verifier, tablePos), 
			INewSplineStopTarget_Union.IVehicleNewSplineStopTarget => IVehicleNewSplineStopTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
