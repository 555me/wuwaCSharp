using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISplineMovePattern_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISplineMovePattern_Union)typeId switch
		{
			ISplineMovePattern_Union.ISplineMovePattern => ISplineMovePatternVerify.Verify(verifier, tablePos), 
			ISplineMovePattern_Union.IPathLineMove => IPathLineMoveVerify.Verify(verifier, tablePos), 
			ISplineMovePattern_Union.IRacingTrackMove => IRacingTrackMoveVerify.Verify(verifier, tablePos), 
			ISplineMovePattern_Union.ISlideTrackMove => ISlideTrackMoveVerify.Verify(verifier, tablePos), 
			ISplineMovePattern_Union.IAirPassageMove => IAirPassageMoveVerify.Verify(verifier, tablePos), 
			ISplineMovePattern_Union.IMechaAirPassageMove => IMechaAirPassageMoveVerify.Verify(verifier, tablePos), 
			ISplineMovePattern_Union.IPetalGrabMove => IPetalGrabMoveVerify.Verify(verifier, tablePos), 
			ISplineMovePattern_Union.IMotorcycleTrack => IMotorcycleTrackVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
