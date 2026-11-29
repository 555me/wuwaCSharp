using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IChangeEntityState_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IChangeEntityState_Union)typeId switch
		{
			IChangeEntityState_Union.IChangeEntityState => IChangeEntityStateVerify.Verify(verifier, tablePos), 
			IChangeEntityState_Union.IChangeEntityStateDirectly => IChangeEntityStateDirectlyVerify.Verify(verifier, tablePos), 
			IChangeEntityState_Union.IChangeEntityStateBatchDirectly => IChangeEntityStateBatchDirectlyVerify.Verify(verifier, tablePos), 
			IChangeEntityState_Union.IChangeEntityStateLoop => IChangeEntityStateLoopVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
