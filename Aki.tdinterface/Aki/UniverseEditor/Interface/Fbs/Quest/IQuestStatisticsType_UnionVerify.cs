using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IQuestStatisticsType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IQuestStatisticsType_Union)typeId switch
		{
			IQuestStatisticsType_Union.IQuestStatisticsType => IQuestStatisticsTypeVerify.Verify(verifier, tablePos), 
			IQuestStatisticsType_Union.IQuestStatisticsCollect => IQuestStatisticsCollectVerify.Verify(verifier, tablePos), 
			IQuestStatisticsType_Union.IQuestStatisticsUseSkill => IQuestStatisticsUseSkillVerify.Verify(verifier, tablePos), 
			IQuestStatisticsType_Union.IQuestStatisticsUseSkillNew => IQuestStatisticsUseSkillNewVerify.Verify(verifier, tablePos), 
			IQuestStatisticsType_Union.IQuestStatisticsPlayerTriggerMotion => IQuestStatisticsPlayerTriggerMotionVerify.Verify(verifier, tablePos), 
			IQuestStatisticsType_Union.IQuestStaticTimer => IQuestStaticTimerVerify.Verify(verifier, tablePos), 
			IQuestStatisticsType_Union.IQuestMonsterPoint => IQuestMonsterPointVerify.Verify(verifier, tablePos), 
			IQuestStatisticsType_Union.IQuestMonsterRemainingHealth => IQuestMonsterRemainingHealthVerify.Verify(verifier, tablePos), 
			IQuestStatisticsType_Union.IQuestMonsterHealthScore => IQuestMonsterHealthScoreVerify.Verify(verifier, tablePos), 
			IQuestStatisticsType_Union.IQuestPlayerHitStatistics => IQuestPlayerHitStatisticsVerify.Verify(verifier, tablePos), 
			IQuestStatisticsType_Union.IQuestMechaTrackScore => IQuestMechaTrackScoreVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
