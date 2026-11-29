using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IRemoveEffectBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRemoveEffectBase_Union)typeId switch
		{
			IRemoveEffectBase_Union.IRemoveEffectBase => IRemoveEffectBaseVerify.Verify(verifier, tablePos), 
			IRemoveEffectBase_Union.IRemoveScreenEffect => IRemoveScreenEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
