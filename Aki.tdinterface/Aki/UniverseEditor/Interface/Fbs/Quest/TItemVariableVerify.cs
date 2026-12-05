using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TItemVariableVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TItemVariable)typeId switch
		{
			TItemVariable.IItemIdVariable => IItemIdVariableVerify.Verify(verifier, tablePos), 
			TItemVariable.IItemTypeVariable => IItemTypeVariableVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
