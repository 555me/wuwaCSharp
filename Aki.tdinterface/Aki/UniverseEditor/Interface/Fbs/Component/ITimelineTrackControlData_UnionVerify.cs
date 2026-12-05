using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ITimelineTrackControlData_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITimelineTrackControlData_Union)typeId switch
		{
			ITimelineTrackControlData_Union.ITimelineTrackControlData => ITimelineTrackControlDataVerify.Verify(verifier, tablePos), 
			ITimelineTrackControlData_Union.ISequenceTrackControl => ISequenceTrackControlVerify.Verify(verifier, tablePos), 
			ITimelineTrackControlData_Union.IEntityTrackControl => IEntityTrackControlVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
