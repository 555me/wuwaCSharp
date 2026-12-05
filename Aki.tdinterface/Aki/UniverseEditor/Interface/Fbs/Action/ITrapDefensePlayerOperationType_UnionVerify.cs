using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITrapDefensePlayerOperationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITrapDefensePlayerOperationType_Union)typeId switch
		{
			ITrapDefensePlayerOperationType_Union.ITrapDefensePlayerOperationType => ITrapDefensePlayerOperationTypeVerify.Verify(verifier, tablePos), 
			ITrapDefensePlayerOperationType_Union.ITrapDefensePlayerOperationRecycleTrap => ITrapDefensePlayerOperationRecycleTrapVerify.Verify(verifier, tablePos), 
			ITrapDefensePlayerOperationType_Union.ITrapDefensePlayerOperationConstructTrap => ITrapDefensePlayerOperationConstructTrapVerify.Verify(verifier, tablePos), 
			ITrapDefensePlayerOperationType_Union.ITrapDefensePlayerOperationSpawnMonster => ITrapDefensePlayerOperationSpawnMonsterVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
