using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IWuWaGoHintStepBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IWuWaGoHintStepBase_Union)typeId switch
		{
			IWuWaGoHintStepBase_Union.IWuWaGoHintStepBase => IWuWaGoHintStepBaseVerify.Verify(verifier, tablePos), 
			IWuWaGoHintStepBase_Union.IWuWaGoHintStepMove => IWuWaGoHintStepMoveVerify.Verify(verifier, tablePos), 
			IWuWaGoHintStepBase_Union.IWuWaGoHintStepInteract => IWuWaGoHintStepInteractVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
