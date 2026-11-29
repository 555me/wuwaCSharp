using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TRefreshConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRefreshCondition)typeId switch
		{
			TRefreshCondition.IRefreshOnDeath => IRefreshOnDeathVerify.Verify(verifier, tablePos), 
			TRefreshCondition.IRefreshOnHostInteract => IRefreshOnHostInteractVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
