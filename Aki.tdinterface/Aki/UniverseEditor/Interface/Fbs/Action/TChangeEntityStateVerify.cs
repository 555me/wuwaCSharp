using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TChangeEntityStateVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TChangeEntityState)typeId switch
		{
			TChangeEntityState.IChangeEntityStateBatchDirectly => IChangeEntityStateBatchDirectlyVerify.Verify(verifier, tablePos), 
			TChangeEntityState.IChangeEntityStateDirectly => IChangeEntityStateDirectlyVerify.Verify(verifier, tablePos), 
			TChangeEntityState.IChangeEntityStateLoop => IChangeEntityStateLoopVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
