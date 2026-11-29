using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TFollowTrackEndOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFollowTrackEndOption)typeId switch
		{
			TFollowTrackEndOption.IFollowTrackToFoundation => IFollowTrackToFoundationVerify.Verify(verifier, tablePos), 
			TFollowTrackEndOption.IFollowTrackToSplineDestination => IFollowTrackToSplineDestinationVerify.Verify(verifier, tablePos), 
			TFollowTrackEndOption.IFollowTrackToStart => IFollowTrackToStartVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
