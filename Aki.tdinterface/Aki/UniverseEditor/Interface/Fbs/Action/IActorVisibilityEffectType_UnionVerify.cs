using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IActorVisibilityEffectType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IActorVisibilityEffectType_Union)typeId switch
		{
			IActorVisibilityEffectType_Union.IActorVisibilityEffectType => IActorVisibilityEffectTypeVerify.Verify(verifier, tablePos), 
			IActorVisibilityEffectType_Union.IActorVisibilityEffectDefault => IActorVisibilityEffectDefaultVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
