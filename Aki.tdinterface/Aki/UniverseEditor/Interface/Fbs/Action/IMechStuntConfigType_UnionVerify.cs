using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IMechStuntConfigType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMechStuntConfigType_Union)typeId switch
		{
			IMechStuntConfigType_Union.IMechStuntConfigType => IMechStuntConfigTypeVerify.Verify(verifier, tablePos), 
			IMechStuntConfigType_Union.IMechStuntDive => IMechStuntDiveVerify.Verify(verifier, tablePos), 
			IMechStuntConfigType_Union.IMechStuntClimbFly => IMechStuntClimbFlyVerify.Verify(verifier, tablePos), 
			IMechStuntConfigType_Union.IMechStuntLevelFly => IMechStuntLevelFlyVerify.Verify(verifier, tablePos), 
			IMechStuntConfigType_Union.IMechStuntHighSpeed => IMechStuntHighSpeedVerify.Verify(verifier, tablePos), 
			IMechStuntConfigType_Union.IMechStuntWater => IMechStuntWaterVerify.Verify(verifier, tablePos), 
			IMechStuntConfigType_Union.IMechStuntBurrow => IMechStuntBurrowVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
