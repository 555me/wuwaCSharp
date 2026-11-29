using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IClientEventPianoEvent_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IClientEventPianoEvent_Union)typeId switch
		{
			IClientEventPianoEvent_Union.IClientEventPianoEvent => IClientEventPianoEventVerify.Verify(verifier, tablePos), 
			IClientEventPianoEvent_Union.IClientEventPianoUpdateSubtitle => IClientEventPianoUpdateSubtitleVerify.Verify(verifier, tablePos), 
			IClientEventPianoEvent_Union.IClientEventPianoSwitchPhase => IClientEventPianoSwitchPhaseVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
