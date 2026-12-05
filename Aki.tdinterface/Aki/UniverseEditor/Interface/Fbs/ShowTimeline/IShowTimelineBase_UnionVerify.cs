using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public static class IShowTimelineBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IShowTimelineBase_Union)typeId switch
		{
			IShowTimelineBase_Union.IShowTimelineBase => IShowTimelineBaseVerify.Verify(verifier, tablePos), 
			IShowTimelineBase_Union.IShowTimelineCheckpoint => IShowTimelineCheckpointVerify.Verify(verifier, tablePos), 
			IShowTimelineBase_Union.IShowTimelineInput => IShowTimelineInputVerify.Verify(verifier, tablePos), 
			IShowTimelineBase_Union.IShowTimelineAction => IShowTimelineActionVerify.Verify(verifier, tablePos), 
			IShowTimelineBase_Union.IShowTimelineBuff => IShowTimelineBuffVerify.Verify(verifier, tablePos), 
			IShowTimelineBase_Union.IShowTimelineGuide => IShowTimelineGuideVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
