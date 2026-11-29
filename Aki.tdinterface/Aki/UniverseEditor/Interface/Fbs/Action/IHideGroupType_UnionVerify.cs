using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IHideGroupType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IHideGroupType_Union)typeId switch
		{
			IHideGroupType_Union.IHideGroupType => IHideGroupTypeVerify.Verify(verifier, tablePos), 
			IHideGroupType_Union.IHideWorldMonsterAndMonsterTreasureGroup => IHideWorldMonsterAndMonsterTreasureGroupVerify.Verify(verifier, tablePos), 
			IHideGroupType_Union.IHideWorldEntityAndLevelPlayGroup => IHideWorldEntityAndLevelPlayGroupVerify.Verify(verifier, tablePos), 
			IHideGroupType_Union.IHideSpecifyEntityGroup => IHideSpecifyEntityGroupVerify.Verify(verifier, tablePos), 
			IHideGroupType_Union.IHideSpecifyLevelPlayGroup => IHideSpecifyLevelPlayGroupVerify.Verify(verifier, tablePos), 
			IHideGroupType_Union.IHideSpecifyDataLayers => IHideSpecifyDataLayersVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
