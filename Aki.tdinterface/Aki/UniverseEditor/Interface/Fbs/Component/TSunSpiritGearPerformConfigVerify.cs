using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TSunSpiritGearPerformConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSunSpiritGearPerformConfig)typeId switch
		{
			TSunSpiritGearPerformConfig.ISunSpiritGearPerformScaleUp => ISunSpiritGearPerformScaleUpVerify.Verify(verifier, tablePos), 
			TSunSpiritGearPerformConfig.ISunSpiritGearPerformToGearRelativePos => ISunSpiritGearPerformToGearRelativePosVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
