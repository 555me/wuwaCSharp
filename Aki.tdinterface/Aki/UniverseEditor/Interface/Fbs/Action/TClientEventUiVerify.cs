using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TClientEventUiVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TClientEventUi)typeId switch
		{
			TClientEventUi.IClientEventUiFlyingFlower => IClientEventUiFlyingFlowerVerify.Verify(verifier, tablePos), 
			TClientEventUi.IClientEventUiPlayPiano => IClientEventUiPlayPianoVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
