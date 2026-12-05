using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class INearbyTracking_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INearbyTracking_Union)typeId switch
		{
			INearbyTracking_Union.INearbyTracking => INearbyTrackingVerify.Verify(verifier, tablePos), 
			INearbyTracking_Union.IIconNearbyTracking => IIconNearbyTrackingVerify.Verify(verifier, tablePos), 
			INearbyTracking_Union.IAudioPointNearbyTracking => IAudioPointNearbyTrackingVerify.Verify(verifier, tablePos), 
			INearbyTracking_Union.ICompassTracking => ICompassTrackingVerify.Verify(verifier, tablePos), 
			INearbyTracking_Union.IDarkTideNearbyTracking => IDarkTideNearbyTrackingVerify.Verify(verifier, tablePos), 
			INearbyTracking_Union.IStealthNearbyTracking => IStealthNearbyTrackingVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
