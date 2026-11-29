using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IQuestScheduleType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IQuestScheduleType_Union)typeId switch
		{
			IQuestScheduleType_Union.IQuestScheduleType => IQuestScheduleTypeVerify.Verify(verifier, tablePos), 
			IQuestScheduleType_Union.IQuestScheduleNone => IQuestScheduleNoneVerify.Verify(verifier, tablePos), 
			IQuestScheduleType_Union.IQuestScheduleEntityHP => IQuestScheduleEntityHPVerify.Verify(verifier, tablePos), 
			IQuestScheduleType_Union.IQuestScheduleScore => IQuestScheduleScoreVerify.Verify(verifier, tablePos), 
			IQuestScheduleType_Union.IQuestScheduleChildQuestCompleted => IQuestScheduleChildQuestCompletedVerify.Verify(verifier, tablePos), 
			IQuestScheduleType_Union.IQuestScheduleChildQuestCompletedCount => IQuestScheduleChildQuestCompletedCountVerify.Verify(verifier, tablePos), 
			IQuestScheduleType_Union.IQuestScheduleTowerChallengeTitle => IQuestScheduleTowerChallengeTitleVerify.Verify(verifier, tablePos), 
			IQuestScheduleType_Union.IQuestScheduleRoleTowerChallengeTitle => IQuestScheduleRoleTowerChallengeTitleVerify.Verify(verifier, tablePos), 
			IQuestScheduleType_Union.IQuestScheduleBtTreeVar => IQuestScheduleBtTreeVarVerify.Verify(verifier, tablePos), 
			IQuestScheduleType_Union.IQuestScheduleMultiBtTreeVar => IQuestScheduleMultiBtTreeVarVerify.Verify(verifier, tablePos), 
			IQuestScheduleType_Union.IQuestScheduleTimeLeft => IQuestScheduleTimeLeftVerify.Verify(verifier, tablePos), 
			IQuestScheduleType_Union.IQuestScheduleMeetCondition => IQuestScheduleMeetConditionVerify.Verify(verifier, tablePos), 
			IQuestScheduleType_Union.IQuestScheduleProgressValue => IQuestScheduleProgressValueVerify.Verify(verifier, tablePos), 
			IQuestScheduleType_Union.IQuestScheduleDistanceValue => IQuestScheduleDistanceValueVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
