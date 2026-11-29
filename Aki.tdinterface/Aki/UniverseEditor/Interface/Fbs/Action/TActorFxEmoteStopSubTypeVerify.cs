using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TActorFxEmoteStopSubTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TActorFxEmoteStopSubType)typeId switch
		{
			TActorFxEmoteStopSubType.IActorFxEmoteStopAll => IActorFxEmoteStopAllVerify.Verify(verifier, tablePos), 
			TActorFxEmoteStopSubType.IActorFxEmoteStopSockets => IActorFxEmoteStopSocketsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
