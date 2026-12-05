using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TWorldLevelBonusVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TWorldLevelBonus)typeId switch
		{
			TWorldLevelBonus.IAreaBouns => IAreaBounsVerify.Verify(verifier, tablePos), 
			TWorldLevelBonus.IWorldLevelTable => IWorldLevelTableVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
