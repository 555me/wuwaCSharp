using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IClientSetPlayerOperationRestriction_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IClientSetPlayerOperationRestriction_Union)typeId switch
		{
			IClientSetPlayerOperationRestriction_Union.IClientSetPlayerOperationRestriction => IClientSetPlayerOperationRestrictionVerify.Verify(verifier, tablePos), 
			IClientSetPlayerOperationRestriction_Union.IClientEnableAllPlayerOperation => IClientEnableAllPlayerOperationVerify.Verify(verifier, tablePos), 
			IClientSetPlayerOperationRestriction_Union.IClientDisableAllPlayerOperation => IClientDisableAllPlayerOperationVerify.Verify(verifier, tablePos), 
			IClientSetPlayerOperationRestriction_Union.IClientDisableModulePlayerOperation => IClientDisableModulePlayerOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
