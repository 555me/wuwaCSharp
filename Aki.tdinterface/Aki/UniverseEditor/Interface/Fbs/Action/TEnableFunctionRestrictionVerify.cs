using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TEnableFunctionRestrictionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TEnableFunctionRestriction)typeId switch
		{
			TEnableFunctionRestriction.IInteractiveItemsFunction => IInteractiveItemsFunctionVerify.Verify(verifier, tablePos), 
			TEnableFunctionRestriction.IMotorRadioUiFunction => IMotorRadioUiFunctionVerify.Verify(verifier, tablePos), 
			TEnableFunctionRestriction.ITeleportDungeonFunction => ITeleportDungeonFunctionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
