using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TWuWaGoHintStepVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TWuWaGoHintStep)typeId switch
		{
			TWuWaGoHintStep.IWuWaGoHintStepInteract => IWuWaGoHintStepInteractVerify.Verify(verifier, tablePos), 
			TWuWaGoHintStep.IWuWaGoHintStepMove => IWuWaGoHintStepMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
