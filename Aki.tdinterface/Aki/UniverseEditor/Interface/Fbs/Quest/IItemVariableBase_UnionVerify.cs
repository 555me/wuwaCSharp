using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IItemVariableBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IItemVariableBase_Union)typeId switch
		{
			IItemVariableBase_Union.IItemVariableBase => IItemVariableBaseVerify.Verify(verifier, tablePos), 
			IItemVariableBase_Union.IItemIdVariable => IItemIdVariableVerify.Verify(verifier, tablePos), 
			IItemVariableBase_Union.IItemTypeVariable => IItemTypeVariableVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
