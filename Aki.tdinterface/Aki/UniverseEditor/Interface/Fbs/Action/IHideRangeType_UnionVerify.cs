using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IHideRangeType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IHideRangeType_Union)typeId switch
		{
			IHideRangeType_Union.IHideRangeType => IHideRangeTypeVerify.Verify(verifier, tablePos), 
			IHideRangeType_Union.IHideWorldMonsterAndMonsterTreasure => IHideWorldMonsterAndMonsterTreasureVerify.Verify(verifier, tablePos), 
			IHideRangeType_Union.IHideWorldEntityAndLevelPlay => IHideWorldEntityAndLevelPlayVerify.Verify(verifier, tablePos), 
			IHideRangeType_Union.IHideSpecifyEntity => IHideSpecifyEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
