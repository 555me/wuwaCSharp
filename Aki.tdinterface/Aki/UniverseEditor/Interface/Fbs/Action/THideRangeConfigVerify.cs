using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class THideRangeConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (THideRangeConfig)typeId switch
		{
			THideRangeConfig.IHideWorldEntityAndLevelPlay => IHideWorldEntityAndLevelPlayVerify.Verify(verifier, tablePos), 
			THideRangeConfig.IHideWorldMonsterAndMonsterTreasure => IHideWorldMonsterAndMonsterTreasureVerify.Verify(verifier, tablePos), 
			THideRangeConfig.IHideSpecifyEntity => IHideSpecifyEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
