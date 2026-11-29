using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TSpawnMonsterCompleteConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSpawnMonsterCompleteCondition)typeId switch
		{
			TSpawnMonsterCompleteCondition.IAllKillCondition => IAllKillConditionVerify.Verify(verifier, tablePos), 
			TSpawnMonsterCompleteCondition.IDurationCondition => IDurationConditionVerify.Verify(verifier, tablePos), 
			TSpawnMonsterCompleteCondition.IQuantityRefillCondition => IQuantityRefillConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
