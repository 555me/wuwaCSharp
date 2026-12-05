using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISpawnMonsterStartCondition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISpawnMonsterStartCondition_Union)typeId switch
		{
			ISpawnMonsterStartCondition_Union.ISpawnMonsterStartCondition => ISpawnMonsterStartConditionVerify.Verify(verifier, tablePos), 
			ISpawnMonsterStartCondition_Union.IImmediateStartCondition => IImmediateStartConditionVerify.Verify(verifier, tablePos), 
			ISpawnMonsterStartCondition_Union.ITriggerRangeStartCondition => ITriggerRangeStartConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
