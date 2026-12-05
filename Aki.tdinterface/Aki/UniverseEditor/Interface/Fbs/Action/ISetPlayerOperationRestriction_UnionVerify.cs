using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISetPlayerOperationRestriction_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISetPlayerOperationRestriction_Union)typeId switch
		{
			ISetPlayerOperationRestriction_Union.ISetPlayerOperationRestriction => ISetPlayerOperationRestrictionVerify.Verify(verifier, tablePos), 
			ISetPlayerOperationRestriction_Union.IEnableAllPlayerOperation => IEnableAllPlayerOperationVerify.Verify(verifier, tablePos), 
			ISetPlayerOperationRestriction_Union.IDisableAllPlayerOperation => IDisableAllPlayerOperationVerify.Verify(verifier, tablePos), 
			ISetPlayerOperationRestriction_Union.IDisableModulePlayerOperation => IDisableModulePlayerOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
