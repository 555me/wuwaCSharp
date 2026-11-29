using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TBattleConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TBattleCondition)typeId switch
		{
			TBattleCondition.IBattleTagCondition => IBattleTagConditionVerify.Verify(verifier, tablePos), 
			TBattleCondition.ICounterAttackCondition => ICounterAttackConditionVerify.Verify(verifier, tablePos), 
			TBattleCondition.IPerfectDodgeCondition => IPerfectDodgeConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
