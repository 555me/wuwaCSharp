using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IStopNewMoveWithSplineType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IStopNewMoveWithSplineType_Union)typeId switch
		{
			IStopNewMoveWithSplineType_Union.IStopNewMoveWithSplineType => IStopNewMoveWithSplineTypeVerify.Verify(verifier, tablePos), 
			IStopNewMoveWithSplineType_Union.IStopNewMoveWithSplineAtCurrentPos => IStopNewMoveWithSplineAtCurrentPosVerify.Verify(verifier, tablePos), 
			IStopNewMoveWithSplineType_Union.IStopNewMoveWithSplineAtStartPoint => IStopNewMoveWithSplineAtStartPointVerify.Verify(verifier, tablePos), 
			IStopNewMoveWithSplineType_Union.IStopNewMoveWithSplineAtEndPoint => IStopNewMoveWithSplineAtEndPointVerify.Verify(verifier, tablePos), 
			IStopNewMoveWithSplineType_Union.IStopNewMoveWithSplineAtTargetPoint => IStopNewMoveWithSplineAtTargetPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
