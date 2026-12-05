using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TTargetBattleAttributeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTargetBattleAttribute)typeId switch
		{
			TTargetBattleAttribute.ICheckMonsterBattleAttribute => ICheckMonsterBattleAttributeVerify.Verify(verifier, tablePos), 
			TTargetBattleAttribute.ICheckPlayerBattleAttribute => ICheckPlayerBattleAttributeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
