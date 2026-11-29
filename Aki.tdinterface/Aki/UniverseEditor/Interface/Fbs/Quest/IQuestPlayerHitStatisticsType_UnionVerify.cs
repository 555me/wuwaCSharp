using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IQuestPlayerHitStatisticsType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IQuestPlayerHitStatisticsType_Union)typeId switch
		{
			IQuestPlayerHitStatisticsType_Union.IQuestPlayerHitStatisticsType => IQuestPlayerHitStatisticsTypeVerify.Verify(verifier, tablePos), 
			IQuestPlayerHitStatisticsType_Union.IQuestPlayerHitCount => IQuestPlayerHitCountVerify.Verify(verifier, tablePos), 
			IQuestPlayerHitStatisticsType_Union.IQuestPlayerBeDamage => IQuestPlayerBeDamageVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
