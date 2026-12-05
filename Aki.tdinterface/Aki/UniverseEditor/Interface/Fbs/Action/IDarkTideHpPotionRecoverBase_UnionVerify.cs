using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IDarkTideHpPotionRecoverBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDarkTideHpPotionRecoverBase_Union)typeId switch
		{
			IDarkTideHpPotionRecoverBase_Union.IDarkTideHpPotionRecoverBase => IDarkTideHpPotionRecoverBaseVerify.Verify(verifier, tablePos), 
			IDarkTideHpPotionRecoverBase_Union.IDarkTideHpPotionRecoverRefillFull => IDarkTideHpPotionRecoverRefillFullVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
