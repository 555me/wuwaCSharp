using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class THideGroupConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (THideGroupConfig)typeId switch
		{
			THideGroupConfig.IHideSpecifyDataLayers => IHideSpecifyDataLayersVerify.Verify(verifier, tablePos), 
			THideGroupConfig.IHideSpecifyEntityGroup => IHideSpecifyEntityGroupVerify.Verify(verifier, tablePos), 
			THideGroupConfig.IHideSpecifyLevelPlayGroup => IHideSpecifyLevelPlayGroupVerify.Verify(verifier, tablePos), 
			THideGroupConfig.IHideWorldEntityAndLevelPlayGroup => IHideWorldEntityAndLevelPlayGroupVerify.Verify(verifier, tablePos), 
			THideGroupConfig.IHideWorldMonsterAndMonsterTreasureGroup => IHideWorldMonsterAndMonsterTreasureGroupVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
