using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TModifyActorMaterialTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TModifyActorMaterialType)typeId switch
		{
			TModifyActorMaterialType.IChangeActorMaterialData => IChangeActorMaterialDataVerify.Verify(verifier, tablePos), 
			TModifyActorMaterialType.IChangeActorMPC => IChangeActorMPCVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
