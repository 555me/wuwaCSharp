using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public static class TShowTimelineVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TShowTimeline)typeId switch
		{
			TShowTimeline.IShowTimelineAction => IShowTimelineActionVerify.Verify(verifier, tablePos), 
			TShowTimeline.IShowTimelineBuff => IShowTimelineBuffVerify.Verify(verifier, tablePos), 
			TShowTimeline.IShowTimelineCheckpoint => IShowTimelineCheckpointVerify.Verify(verifier, tablePos), 
			TShowTimeline.IShowTimelineGuide => IShowTimelineGuideVerify.Verify(verifier, tablePos), 
			TShowTimeline.IShowTimelineInput => IShowTimelineInputVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
