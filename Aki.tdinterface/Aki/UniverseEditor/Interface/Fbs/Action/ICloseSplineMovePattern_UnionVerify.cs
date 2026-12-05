using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ICloseSplineMovePattern_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICloseSplineMovePattern_Union)typeId switch
		{
			ICloseSplineMovePattern_Union.ICloseSplineMovePattern => ICloseSplineMovePatternVerify.Verify(verifier, tablePos), 
			ICloseSplineMovePattern_Union.ICloseAirPassageMove => ICloseAirPassageMoveVerify.Verify(verifier, tablePos), 
			ICloseSplineMovePattern_Union.ICloseMotorcycleTrackMove => ICloseMotorcycleTrackMoveVerify.Verify(verifier, tablePos), 
			ICloseSplineMovePattern_Union.IClosePathLineMove => IClosePathLineMoveVerify.Verify(verifier, tablePos), 
			ICloseSplineMovePattern_Union.ICloseRacingTrackMove => ICloseRacingTrackMoveVerify.Verify(verifier, tablePos), 
			ICloseSplineMovePattern_Union.ICloseSlideTrackMove => ICloseSlideTrackMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
