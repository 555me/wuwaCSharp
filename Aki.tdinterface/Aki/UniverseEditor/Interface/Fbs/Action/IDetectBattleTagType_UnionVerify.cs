using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IDetectBattleTagType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDetectBattleTagType_Union)typeId switch
		{
			IDetectBattleTagType_Union.IDetectBattleTagType => IDetectBattleTagTypeVerify.Verify(verifier, tablePos), 
			IDetectBattleTagType_Union.IDetectBattleMonsterOnGround => IDetectBattleMonsterOnGroundVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
