using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TTrapDefensePlayerOperationTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTrapDefensePlayerOperationType)typeId switch
		{
			TTrapDefensePlayerOperationType.ITrapDefensePlayerOperationConstructTrap => ITrapDefensePlayerOperationConstructTrapVerify.Verify(verifier, tablePos), 
			TTrapDefensePlayerOperationType.ITrapDefensePlayerOperationRecycleTrap => ITrapDefensePlayerOperationRecycleTrapVerify.Verify(verifier, tablePos), 
			TTrapDefensePlayerOperationType.ITrapDefensePlayerOperationSpawnMonster => ITrapDefensePlayerOperationSpawnMonsterVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
