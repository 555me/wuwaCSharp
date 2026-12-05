using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IMechaTrackScoreDetectionType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMechaTrackScoreDetectionType_Union)typeId switch
		{
			IMechaTrackScoreDetectionType_Union.IMechaTrackScoreDetectionType => IMechaTrackScoreDetectionTypeVerify.Verify(verifier, tablePos), 
			IMechaTrackScoreDetectionType_Union.IMechaTrackScoreStuntAction => IMechaTrackScoreStuntActionVerify.Verify(verifier, tablePos), 
			IMechaTrackScoreDetectionType_Union.IMechaTrackScoreMechanismState => IMechaTrackScoreMechanismStateVerify.Verify(verifier, tablePos), 
			IMechaTrackScoreDetectionType_Union.IMechaTrackScoreTagDetection => IMechaTrackScoreTagDetectionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
