using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TMechaTrackScoreDetectionTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMechaTrackScoreDetectionType)typeId switch
		{
			TMechaTrackScoreDetectionType.IMechaTrackScoreMechanismState => IMechaTrackScoreMechanismStateVerify.Verify(verifier, tablePos), 
			TMechaTrackScoreDetectionType.IMechaTrackScoreStuntAction => IMechaTrackScoreStuntActionVerify.Verify(verifier, tablePos), 
			TMechaTrackScoreDetectionType.IMechaTrackScoreTagDetection => IMechaTrackScoreTagDetectionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
