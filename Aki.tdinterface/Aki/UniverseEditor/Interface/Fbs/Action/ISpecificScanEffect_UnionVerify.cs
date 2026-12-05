using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISpecificScanEffect_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISpecificScanEffect_Union)typeId switch
		{
			ISpecificScanEffect_Union.ISpecificScanEffect => ISpecificScanEffectVerify.Verify(verifier, tablePos), 
			ISpecificScanEffect_Union.IChargeSlashScanEffect => IChargeSlashScanEffectVerify.Verify(verifier, tablePos), 
			ISpecificScanEffect_Union.IFlyingFeatherScanEffect => IFlyingFeatherScanEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
