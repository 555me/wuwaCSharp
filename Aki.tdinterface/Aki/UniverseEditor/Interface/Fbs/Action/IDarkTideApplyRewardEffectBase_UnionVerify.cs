using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IDarkTideApplyRewardEffectBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDarkTideApplyRewardEffectBase_Union)typeId switch
		{
			IDarkTideApplyRewardEffectBase_Union.IDarkTideApplyRewardEffectBase => IDarkTideApplyRewardEffectBaseVerify.Verify(verifier, tablePos), 
			IDarkTideApplyRewardEffectBase_Union.IDarkTideApplyRewardEffectRefreshDyingCount => IDarkTideApplyRewardEffectRefreshDyingCountVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
