using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IInteractEntityPartBindBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInteractEntityPartBindBase_Union)typeId switch
		{
			IInteractEntityPartBindBase_Union.IInteractEntityPartBindBase => IInteractEntityPartBindBaseVerify.Verify(verifier, tablePos), 
			IInteractEntityPartBindBase_Union.IInteractEntityPartPrefabBind => IInteractEntityPartPrefabBindVerify.Verify(verifier, tablePos), 
			IInteractEntityPartBindBase_Union.IInteractEntityPartModelBind => IInteractEntityPartModelBindVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
