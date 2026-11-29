using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISpawnMonsterCompleteCondition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISpawnMonsterCompleteCondition_Union)typeId switch
		{
			ISpawnMonsterCompleteCondition_Union.ISpawnMonsterCompleteCondition => ISpawnMonsterCompleteConditionVerify.Verify(verifier, tablePos), 
			ISpawnMonsterCompleteCondition_Union.IAllKillCondition => IAllKillConditionVerify.Verify(verifier, tablePos), 
			ISpawnMonsterCompleteCondition_Union.IDurationCondition => IDurationConditionVerify.Verify(verifier, tablePos), 
			ISpawnMonsterCompleteCondition_Union.IQuantityRefillCondition => IQuantityRefillConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
