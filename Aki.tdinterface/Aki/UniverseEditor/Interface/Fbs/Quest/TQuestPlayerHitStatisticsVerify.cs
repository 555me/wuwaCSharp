using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TQuestPlayerHitStatisticsVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TQuestPlayerHitStatistics)typeId switch
		{
			TQuestPlayerHitStatistics.IQuestPlayerBeDamage => IQuestPlayerBeDamageVerify.Verify(verifier, tablePos), 
			TQuestPlayerHitStatistics.IQuestPlayerHitCount => IQuestPlayerHitCountVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
