using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IBattleCondition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBattleCondition_Union)typeId switch
		{
			IBattleCondition_Union.IBattleCondition => IBattleConditionVerify.Verify(verifier, tablePos), 
			IBattleCondition_Union.IBattleTagCondition => IBattleTagConditionVerify.Verify(verifier, tablePos), 
			IBattleCondition_Union.IPerfectDodgeCondition => IPerfectDodgeConditionVerify.Verify(verifier, tablePos), 
			IBattleCondition_Union.ICounterAttackCondition => ICounterAttackConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
