using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TMechStuntConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMechStuntConfig)typeId switch
		{
			TMechStuntConfig.IMechStuntBurrow => IMechStuntBurrowVerify.Verify(verifier, tablePos), 
			TMechStuntConfig.IMechStuntClimbFly => IMechStuntClimbFlyVerify.Verify(verifier, tablePos), 
			TMechStuntConfig.IMechStuntDive => IMechStuntDiveVerify.Verify(verifier, tablePos), 
			TMechStuntConfig.IMechStuntHighSpeed => IMechStuntHighSpeedVerify.Verify(verifier, tablePos), 
			TMechStuntConfig.IMechStuntLevelFly => IMechStuntLevelFlyVerify.Verify(verifier, tablePos), 
			TMechStuntConfig.IMechStuntWater => IMechStuntWaterVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
