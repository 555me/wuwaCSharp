using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class TDartSkillConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TDartSkillCondition)typeId switch
		{
			TDartSkillCondition.IBehindScoreGeCondition => IBehindScoreGeConditionVerify.Verify(verifier, tablePos), 
			TDartSkillCondition.IBehindScoreLeCondition => IBehindScoreLeConditionVerify.Verify(verifier, tablePos), 
			TDartSkillCondition.IFirstRoundsCondition => IFirstRoundsConditionVerify.Verify(verifier, tablePos), 
			TDartSkillCondition.IRemainScoreCanWinCondition => IRemainScoreCanWinConditionVerify.Verify(verifier, tablePos), 
			TDartSkillCondition.IRemainScoreGeCondition => IRemainScoreGeConditionVerify.Verify(verifier, tablePos), 
			TDartSkillCondition.IRemainScoreLeCondition => IRemainScoreLeConditionVerify.Verify(verifier, tablePos), 
			TDartSkillCondition.IRoundIndexCondition => IRoundIndexConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
