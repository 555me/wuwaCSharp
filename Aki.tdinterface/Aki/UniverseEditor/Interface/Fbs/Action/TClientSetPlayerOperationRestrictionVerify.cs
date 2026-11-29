using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TClientSetPlayerOperationRestrictionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TClientSetPlayerOperationRestriction)typeId switch
		{
			TClientSetPlayerOperationRestriction.IClientDisableAllPlayerOperation => IClientDisableAllPlayerOperationVerify.Verify(verifier, tablePos), 
			TClientSetPlayerOperationRestriction.IClientDisableModulePlayerOperation => IClientDisableModulePlayerOperationVerify.Verify(verifier, tablePos), 
			TClientSetPlayerOperationRestriction.IClientEnableAllPlayerOperation => IClientEnableAllPlayerOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
