using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IWorldLevelBonusType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IWorldLevelBonusType_Union)typeId switch
		{
			IWorldLevelBonusType_Union.IWorldLevelBonusType => IWorldLevelBonusTypeVerify.Verify(verifier, tablePos), 
			IWorldLevelBonusType_Union.IAreaBouns => IAreaBounsVerify.Verify(verifier, tablePos), 
			IWorldLevelBonusType_Union.IWorldLevelTable => IWorldLevelTableVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
