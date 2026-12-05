using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TQuestStatisticsVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TQuestStatistics)typeId switch
		{
			TQuestStatistics.IQuestMechaTrackScore => IQuestMechaTrackScoreVerify.Verify(verifier, tablePos), 
			TQuestStatistics.IQuestMonsterHealthScore => IQuestMonsterHealthScoreVerify.Verify(verifier, tablePos), 
			TQuestStatistics.IQuestMonsterPoint => IQuestMonsterPointVerify.Verify(verifier, tablePos), 
			TQuestStatistics.IQuestMonsterRemainingHealth => IQuestMonsterRemainingHealthVerify.Verify(verifier, tablePos), 
			TQuestStatistics.IQuestPlayerHitStatistics => IQuestPlayerHitStatisticsVerify.Verify(verifier, tablePos), 
			TQuestStatistics.IQuestStaticTimer => IQuestStaticTimerVerify.Verify(verifier, tablePos), 
			TQuestStatistics.IQuestStatisticsCollect => IQuestStatisticsCollectVerify.Verify(verifier, tablePos), 
			TQuestStatistics.IQuestStatisticsPlayerTriggerMotion => IQuestStatisticsPlayerTriggerMotionVerify.Verify(verifier, tablePos), 
			TQuestStatistics.IQuestStatisticsUseSkill => IQuestStatisticsUseSkillVerify.Verify(verifier, tablePos), 
			TQuestStatistics.IQuestStatisticsUseSkillNew => IQuestStatisticsUseSkillNewVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
