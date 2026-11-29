using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class IDartSkillConditionType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDartSkillConditionType_Union)typeId switch
		{
			IDartSkillConditionType_Union.IDartSkillConditionType => IDartSkillConditionTypeVerify.Verify(verifier, tablePos), 
			IDartSkillConditionType_Union.IRemainScoreGeCondition => IRemainScoreGeConditionVerify.Verify(verifier, tablePos), 
			IDartSkillConditionType_Union.IRemainScoreLeCondition => IRemainScoreLeConditionVerify.Verify(verifier, tablePos), 
			IDartSkillConditionType_Union.IBehindScoreGeCondition => IBehindScoreGeConditionVerify.Verify(verifier, tablePos), 
			IDartSkillConditionType_Union.IBehindScoreLeCondition => IBehindScoreLeConditionVerify.Verify(verifier, tablePos), 
			IDartSkillConditionType_Union.IRemainScoreCanWinCondition => IRemainScoreCanWinConditionVerify.Verify(verifier, tablePos), 
			IDartSkillConditionType_Union.IRoundIndexCondition => IRoundIndexConditionVerify.Verify(verifier, tablePos), 
			IDartSkillConditionType_Union.IFirstRoundsCondition => IFirstRoundsConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
