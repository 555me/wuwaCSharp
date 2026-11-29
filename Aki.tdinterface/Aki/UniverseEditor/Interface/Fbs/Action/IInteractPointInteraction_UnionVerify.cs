using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IInteractPointInteraction_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInteractPointInteraction_Union)typeId switch
		{
			IInteractPointInteraction_Union.IInteractPointInteraction => IInteractPointInteractionVerify.Verify(verifier, tablePos), 
			IInteractPointInteraction_Union.IDragInteractPointInteraction => IDragInteractPointInteractionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
