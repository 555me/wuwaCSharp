using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TTrackTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTrackType)typeId switch
		{
			TTrackType.ITrackCaptureVisions => ITrackCaptureVisionsVerify.Verify(verifier, tablePos), 
			TTrackType.ITrackEntities => ITrackEntitiesVerify.Verify(verifier, tablePos), 
			TTrackType.ITrackEntityGroup => ITrackEntityGroupVerify.Verify(verifier, tablePos), 
			TTrackType.ITrackLevelPlay => ITrackLevelPlayVerify.Verify(verifier, tablePos), 
			TTrackType.ITrackLocations => ITrackLocationsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
