using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSetPlayerOperationRestrictionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSetPlayerOperationRestriction)typeId switch
		{
			TSetPlayerOperationRestriction.IDisableAllPlayerOperation => IDisableAllPlayerOperationVerify.Verify(verifier, tablePos), 
			TSetPlayerOperationRestriction.IDisableModulePlayerOperation => IDisableModulePlayerOperationVerify.Verify(verifier, tablePos), 
			TSetPlayerOperationRestriction.IEnableAllPlayerOperation => IEnableAllPlayerOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
