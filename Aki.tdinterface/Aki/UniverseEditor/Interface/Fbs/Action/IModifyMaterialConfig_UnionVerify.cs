using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IModifyMaterialConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IModifyMaterialConfig_Union)typeId switch
		{
			IModifyMaterialConfig_Union.IModifyMaterialConfig => IModifyMaterialConfigVerify.Verify(verifier, tablePos), 
			IModifyMaterialConfig_Union.IChangeActorMaterialData => IChangeActorMaterialDataVerify.Verify(verifier, tablePos), 
			IModifyMaterialConfig_Union.IChangeActorMPC => IChangeActorMPCVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
