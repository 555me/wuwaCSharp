using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IEnableFunction_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEnableFunction_Union)typeId switch
		{
			IEnableFunction_Union.IEnableFunction => IEnableFunctionVerify.Verify(verifier, tablePos), 
			IEnableFunction_Union.ITeleportDungeonFunction => ITeleportDungeonFunctionVerify.Verify(verifier, tablePos), 
			IEnableFunction_Union.IMotorRadioUiFunction => IMotorRadioUiFunctionVerify.Verify(verifier, tablePos), 
			IEnableFunction_Union.IInteractiveItemsFunction => IInteractiveItemsFunctionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
