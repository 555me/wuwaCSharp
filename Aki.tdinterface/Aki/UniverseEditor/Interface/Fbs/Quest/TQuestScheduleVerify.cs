using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TQuestScheduleVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TQuestSchedule)typeId switch
		{
			TQuestSchedule.IQuestScheduleBtTreeVar => IQuestScheduleBtTreeVarVerify.Verify(verifier, tablePos), 
			TQuestSchedule.IQuestScheduleChildQuestCompleted => IQuestScheduleChildQuestCompletedVerify.Verify(verifier, tablePos), 
			TQuestSchedule.IQuestScheduleChildQuestCompletedCount => IQuestScheduleChildQuestCompletedCountVerify.Verify(verifier, tablePos), 
			TQuestSchedule.IQuestScheduleDistanceValue => IQuestScheduleDistanceValueVerify.Verify(verifier, tablePos), 
			TQuestSchedule.IQuestScheduleEntityHP => IQuestScheduleEntityHPVerify.Verify(verifier, tablePos), 
			TQuestSchedule.IQuestScheduleMeetCondition => IQuestScheduleMeetConditionVerify.Verify(verifier, tablePos), 
			TQuestSchedule.IQuestScheduleMultiBtTreeVar => IQuestScheduleMultiBtTreeVarVerify.Verify(verifier, tablePos), 
			TQuestSchedule.IQuestScheduleNone => IQuestScheduleNoneVerify.Verify(verifier, tablePos), 
			TQuestSchedule.IQuestScheduleProgressValue => IQuestScheduleProgressValueVerify.Verify(verifier, tablePos), 
			TQuestSchedule.IQuestScheduleRoleTowerChallengeTitle => IQuestScheduleRoleTowerChallengeTitleVerify.Verify(verifier, tablePos), 
			TQuestSchedule.IQuestScheduleScore => IQuestScheduleScoreVerify.Verify(verifier, tablePos), 
			TQuestSchedule.IQuestScheduleTimeLeft => IQuestScheduleTimeLeftVerify.Verify(verifier, tablePos), 
			TQuestSchedule.IQuestScheduleTowerChallengeTitle => IQuestScheduleTowerChallengeTitleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
