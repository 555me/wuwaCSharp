using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TPos2Verify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPos2)typeId switch
		{
			TPos2.IAbsolutePos2 => IAbsolutePos2Verify.Verify(verifier, tablePos), 
			TPos2.IEntityPos2 => IEntityPos2Verify.Verify(verifier, tablePos), 
			TPos2.IPlayerPos2 => IPlayerPos2Verify.Verify(verifier, tablePos), 
			TPos2.IEffectPlayerPos2 => IEffectPlayerPos2Verify.Verify(verifier, tablePos), 
			TPos2.IEffectEntityPos2 => IEffectEntityPos2Verify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
