using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TStopNewMoveWithSplineTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TStopNewMoveWithSplineType)typeId switch
		{
			TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtCurrentPos => IStopNewMoveWithSplineAtCurrentPosVerify.Verify(verifier, tablePos), 
			TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtEndPoint => IStopNewMoveWithSplineAtEndPointVerify.Verify(verifier, tablePos), 
			TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtStartPoint => IStopNewMoveWithSplineAtStartPointVerify.Verify(verifier, tablePos), 
			TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtTargetPoint => IStopNewMoveWithSplineAtTargetPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
