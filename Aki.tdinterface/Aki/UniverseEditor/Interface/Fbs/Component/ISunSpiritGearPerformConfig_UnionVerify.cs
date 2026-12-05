using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISunSpiritGearPerformConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISunSpiritGearPerformConfig_Union)typeId switch
		{
			ISunSpiritGearPerformConfig_Union.ISunSpiritGearPerformConfig => ISunSpiritGearPerformConfigVerify.Verify(verifier, tablePos), 
			ISunSpiritGearPerformConfig_Union.ISunSpiritGearPerformToGearRelativePos => ISunSpiritGearPerformToGearRelativePosVerify.Verify(verifier, tablePos), 
			ISunSpiritGearPerformConfig_Union.ISunSpiritGearPerformScaleUp => ISunSpiritGearPerformScaleUpVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
