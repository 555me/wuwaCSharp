using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TInteractEntityPartBindVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TInteractEntityPartBind)typeId switch
		{
			TInteractEntityPartBind.IInteractEntityPartModelBind => IInteractEntityPartModelBindVerify.Verify(verifier, tablePos), 
			TInteractEntityPartBind.IInteractEntityPartPrefabBind => IInteractEntityPartPrefabBindVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
