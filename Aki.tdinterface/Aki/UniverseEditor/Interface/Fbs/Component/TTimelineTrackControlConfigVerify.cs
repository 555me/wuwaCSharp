using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TTimelineTrackControlConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTimelineTrackControlConfig)typeId switch
		{
			TTimelineTrackControlConfig.IEntityTrackControl => IEntityTrackControlVerify.Verify(verifier, tablePos), 
			TTimelineTrackControlConfig.ISequenceTrackControl => ISequenceTrackControlVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
