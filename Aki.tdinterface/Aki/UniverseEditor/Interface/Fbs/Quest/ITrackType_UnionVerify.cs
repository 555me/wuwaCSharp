using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ITrackType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITrackType_Union)typeId switch
		{
			ITrackType_Union.ITrackType => ITrackTypeVerify.Verify(verifier, tablePos), 
			ITrackType_Union.ITrackLocations => ITrackLocationsVerify.Verify(verifier, tablePos), 
			ITrackType_Union.ITrackEntities => ITrackEntitiesVerify.Verify(verifier, tablePos), 
			ITrackType_Union.ITrackCaptureVisions => ITrackCaptureVisionsVerify.Verify(verifier, tablePos), 
			ITrackType_Union.ITrackEntityGroup => ITrackEntityGroupVerify.Verify(verifier, tablePos), 
			ITrackType_Union.ITrackLevelPlay => ITrackLevelPlayVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
