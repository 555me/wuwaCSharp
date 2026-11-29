using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISetBattleTagType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISetBattleTagType_Union)typeId switch
		{
			ISetBattleTagType_Union.ISetBattleTagType => ISetBattleTagTypeVerify.Verify(verifier, tablePos), 
			ISetBattleTagType_Union.IBattleStateMonsterLanding => IBattleStateMonsterLandingVerify.Verify(verifier, tablePos), 
			ISetBattleTagType_Union.IBattleStateFinalMonsterLanding => IBattleStateFinalMonsterLandingVerify.Verify(verifier, tablePos), 
			ISetBattleTagType_Union.IBattleStateMonsterSleep => IBattleStateMonsterSleepVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
