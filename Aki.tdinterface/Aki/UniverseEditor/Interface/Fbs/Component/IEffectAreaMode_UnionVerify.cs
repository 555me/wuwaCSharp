using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IEffectAreaMode_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEffectAreaMode_Union)typeId switch
		{
			IEffectAreaMode_Union.IEffectAreaMode => IEffectAreaModeVerify.Verify(verifier, tablePos), 
			IEffectAreaMode_Union.IBuffArea => IBuffAreaVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
