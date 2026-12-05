using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IFollowTrackEndType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFollowTrackEndType_Union)typeId switch
		{
			IFollowTrackEndType_Union.IFollowTrackEndType => IFollowTrackEndTypeVerify.Verify(verifier, tablePos), 
			IFollowTrackEndType_Union.IFollowTrackToStart => IFollowTrackToStartVerify.Verify(verifier, tablePos), 
			IFollowTrackEndType_Union.IFollowTrackToFoundation => IFollowTrackToFoundationVerify.Verify(verifier, tablePos), 
			IFollowTrackEndType_Union.IFollowTrackToSplineDestination => IFollowTrackToSplineDestinationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
