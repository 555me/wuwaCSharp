using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class INpcLeisureInteractType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INpcLeisureInteractType_Union)typeId switch
		{
			INpcLeisureInteractType_Union.INpcLeisureInteractType => INpcLeisureInteractTypeVerify.Verify(verifier, tablePos), 
			INpcLeisureInteractType_Union.INpcSitDown => INpcSitDownVerify.Verify(verifier, tablePos), 
			INpcLeisureInteractType_Union.INpcSwing => INpcSwingVerify.Verify(verifier, tablePos), 
			INpcLeisureInteractType_Union.INpcSwingGetUp => INpcSwingGetUpVerify.Verify(verifier, tablePos), 
			INpcLeisureInteractType_Union.INpcExitCurrentInteract => INpcExitCurrentInteractVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
