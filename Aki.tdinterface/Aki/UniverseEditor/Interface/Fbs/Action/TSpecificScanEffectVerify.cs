using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSpecificScanEffectVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSpecificScanEffect)typeId switch
		{
			TSpecificScanEffect.IChargeSlashScanEffect => IChargeSlashScanEffectVerify.Verify(verifier, tablePos), 
			TSpecificScanEffect.IFlyingFeatherScanEffect => IFlyingFeatherScanEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
