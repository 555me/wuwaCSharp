using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPickInteraction_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPickInteraction_Union)typeId switch
		{
			IPickInteraction_Union.IPickInteraction => IPickInteractionVerify.Verify(verifier, tablePos), 
			IPickInteraction_Union.IChessmanPickInteraction => IChessmanPickInteractionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
