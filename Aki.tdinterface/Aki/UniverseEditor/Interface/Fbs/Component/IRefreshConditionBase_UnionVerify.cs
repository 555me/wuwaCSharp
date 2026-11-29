using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IRefreshConditionBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRefreshConditionBase_Union)typeId switch
		{
			IRefreshConditionBase_Union.IRefreshConditionBase => IRefreshConditionBaseVerify.Verify(verifier, tablePos), 
			IRefreshConditionBase_Union.IRefreshOnDeath => IRefreshOnDeathVerify.Verify(verifier, tablePos), 
			IRefreshConditionBase_Union.IRefreshOnHostInteract => IRefreshOnHostInteractVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
