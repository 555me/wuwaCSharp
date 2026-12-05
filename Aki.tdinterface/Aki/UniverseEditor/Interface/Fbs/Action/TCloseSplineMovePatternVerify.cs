using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TCloseSplineMovePatternVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCloseSplineMovePattern)typeId switch
		{
			TCloseSplineMovePattern.ICloseAirPassageMove => ICloseAirPassageMoveVerify.Verify(verifier, tablePos), 
			TCloseSplineMovePattern.ICloseMotorcycleTrackMove => ICloseMotorcycleTrackMoveVerify.Verify(verifier, tablePos), 
			TCloseSplineMovePattern.IClosePathLineMove => IClosePathLineMoveVerify.Verify(verifier, tablePos), 
			TCloseSplineMovePattern.ICloseRacingTrackMove => ICloseRacingTrackMoveVerify.Verify(verifier, tablePos), 
			TCloseSplineMovePattern.ICloseSlideTrackMove => ICloseSlideTrackMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
