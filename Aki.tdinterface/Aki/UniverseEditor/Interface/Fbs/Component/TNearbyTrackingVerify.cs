using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TNearbyTrackingVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TNearbyTracking)typeId switch
		{
			TNearbyTracking.IAudioPointNearbyTracking => IAudioPointNearbyTrackingVerify.Verify(verifier, tablePos), 
			TNearbyTracking.ICompassTracking => ICompassTrackingVerify.Verify(verifier, tablePos), 
			TNearbyTracking.IDarkTideNearbyTracking => IDarkTideNearbyTrackingVerify.Verify(verifier, tablePos), 
			TNearbyTracking.IIconNearbyTracking => IIconNearbyTrackingVerify.Verify(verifier, tablePos), 
			TNearbyTracking.IStealthNearbyTracking => IStealthNearbyTrackingVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
