using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IClientEventUi_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IClientEventUi_Union)typeId switch
		{
			IClientEventUi_Union.IClientEventUi => IClientEventUiVerify.Verify(verifier, tablePos), 
			IClientEventUi_Union.IClientEventUiPlayPiano => IClientEventUiPlayPianoVerify.Verify(verifier, tablePos), 
			IClientEventUi_Union.IClientEventUiFlyingFlower => IClientEventUiFlyingFlowerVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
