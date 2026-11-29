using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TEffectPos2Verify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TEffectPos2)typeId switch
		{
			TEffectPos2.IAbsolutePos2 => IAbsolutePos2Verify.Verify(verifier, tablePos), 
			TEffectPos2.IEffectEntityPos2 => IEffectEntityPos2Verify.Verify(verifier, tablePos), 
			TEffectPos2.IEffectPlayerPos2 => IEffectPlayerPos2Verify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
