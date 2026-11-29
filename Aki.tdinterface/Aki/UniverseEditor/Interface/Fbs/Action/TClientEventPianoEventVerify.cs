using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TClientEventPianoEventVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TClientEventPianoEvent)typeId switch
		{
			TClientEventPianoEvent.IClientEventPianoSwitchPhase => IClientEventPianoSwitchPhaseVerify.Verify(verifier, tablePos), 
			TClientEventPianoEvent.IClientEventPianoUpdateSubtitle => IClientEventPianoUpdateSubtitleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
