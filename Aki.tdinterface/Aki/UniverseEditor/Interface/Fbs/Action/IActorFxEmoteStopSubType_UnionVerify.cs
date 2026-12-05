using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IActorFxEmoteStopSubType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IActorFxEmoteStopSubType_Union)typeId switch
		{
			IActorFxEmoteStopSubType_Union.IActorFxEmoteStopSubType => IActorFxEmoteStopSubTypeVerify.Verify(verifier, tablePos), 
			IActorFxEmoteStopSubType_Union.IActorFxEmoteStopAll => IActorFxEmoteStopAllVerify.Verify(verifier, tablePos), 
			IActorFxEmoteStopSubType_Union.IActorFxEmoteStopSockets => IActorFxEmoteStopSocketsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
