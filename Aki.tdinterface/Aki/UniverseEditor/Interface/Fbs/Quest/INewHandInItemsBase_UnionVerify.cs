using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class INewHandInItemsBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INewHandInItemsBase_Union)typeId switch
		{
			INewHandInItemsBase_Union.INewHandInItemsBase => INewHandInItemsBaseVerify.Verify(verifier, tablePos), 
			INewHandInItemsBase_Union.INewHandInItemsProjectionMachine => INewHandInItemsProjectionMachineVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
