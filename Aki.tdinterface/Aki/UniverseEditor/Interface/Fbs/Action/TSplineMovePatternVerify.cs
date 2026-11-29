using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSplineMovePatternVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSplineMovePattern)typeId switch
		{
			TSplineMovePattern.IAirPassageMove => IAirPassageMoveVerify.Verify(verifier, tablePos), 
			TSplineMovePattern.IMechaAirPassageMove => IMechaAirPassageMoveVerify.Verify(verifier, tablePos), 
			TSplineMovePattern.IMotorcycleTrack => IMotorcycleTrackVerify.Verify(verifier, tablePos), 
			TSplineMovePattern.IPathLineMove => IPathLineMoveVerify.Verify(verifier, tablePos), 
			TSplineMovePattern.IPetalGrabMove => IPetalGrabMoveVerify.Verify(verifier, tablePos), 
			TSplineMovePattern.IRacingTrackMove => IRacingTrackMoveVerify.Verify(verifier, tablePos), 
			TSplineMovePattern.ISlideTrackMove => ISlideTrackMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
