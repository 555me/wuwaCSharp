using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IBasePos2_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBasePos2_Union)typeId switch
		{
			IBasePos2_Union.IBasePos2 => IBasePos2Verify.Verify(verifier, tablePos), 
			IBasePos2_Union.IPlayerPos2 => IPlayerPos2Verify.Verify(verifier, tablePos), 
			IBasePos2_Union.IEffectPlayerPos2 => IEffectPlayerPos2Verify.Verify(verifier, tablePos), 
			IBasePos2_Union.IEntityPos2 => IEntityPos2Verify.Verify(verifier, tablePos), 
			IBasePos2_Union.IEffectEntityPos2 => IEffectEntityPos2Verify.Verify(verifier, tablePos), 
			IBasePos2_Union.IAbsolutePos2 => IAbsolutePos2Verify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
