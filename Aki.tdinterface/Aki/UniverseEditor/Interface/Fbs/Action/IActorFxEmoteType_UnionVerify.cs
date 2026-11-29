using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IActorFxEmoteType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IActorFxEmoteType_Union)typeId switch
		{
			IActorFxEmoteType_Union.IActorFxEmoteType => IActorFxEmoteTypeVerify.Verify(verifier, tablePos), 
			IActorFxEmoteType_Union.IActorFxEmotePlay => IActorFxEmotePlayVerify.Verify(verifier, tablePos), 
			IActorFxEmoteType_Union.IActorFxEmoteStop => IActorFxEmoteStopVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
