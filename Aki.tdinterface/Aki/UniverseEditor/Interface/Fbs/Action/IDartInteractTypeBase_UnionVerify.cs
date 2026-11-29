using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IDartInteractTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDartInteractTypeBase_Union)typeId switch
		{
			IDartInteractTypeBase_Union.IDartInteractTypeBase => IDartInteractTypeBaseVerify.Verify(verifier, tablePos), 
			IDartInteractTypeBase_Union.IDartMachineInteractType => IDartMachineInteractTypeVerify.Verify(verifier, tablePos), 
			IDartInteractTypeBase_Union.IDartChampionOwnerInteractType => IDartChampionOwnerInteractTypeVerify.Verify(verifier, tablePos), 
			IDartInteractTypeBase_Union.IDartPlayableRoleInteractType => IDartPlayableRoleInteractTypeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
