using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TDartInteractTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TDartInteractType)typeId switch
		{
			TDartInteractType.IDartChampionOwnerInteractType => IDartChampionOwnerInteractTypeVerify.Verify(verifier, tablePos), 
			TDartInteractType.IDartMachineInteractType => IDartMachineInteractTypeVerify.Verify(verifier, tablePos), 
			TDartInteractType.IDartPlayableRoleInteractType => IDartPlayableRoleInteractTypeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
