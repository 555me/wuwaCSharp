using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ITargetBattleAttribute_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITargetBattleAttribute_Union)typeId switch
		{
			ITargetBattleAttribute_Union.ITargetBattleAttribute => ITargetBattleAttributeVerify.Verify(verifier, tablePos), 
			ITargetBattleAttribute_Union.ICheckPlayerBattleAttribute => ICheckPlayerBattleAttributeVerify.Verify(verifier, tablePos), 
			ITargetBattleAttribute_Union.ICheckMonsterBattleAttribute => ICheckMonsterBattleAttributeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
