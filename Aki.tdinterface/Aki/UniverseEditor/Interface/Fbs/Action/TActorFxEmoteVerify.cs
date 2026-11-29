using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TActorFxEmoteVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TActorFxEmote)typeId switch
		{
			TActorFxEmote.IActorFxEmotePlay => IActorFxEmotePlayVerify.Verify(verifier, tablePos), 
			TActorFxEmote.IActorFxEmoteStop => IActorFxEmoteStopVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
