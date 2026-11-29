using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IMonsterCombatInteractionConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMonsterCombatInteractionConfig_Union)typeId switch
		{
			IMonsterCombatInteractionConfig_Union.IMonsterCombatInteractionConfig => IMonsterCombatInteractionConfigVerify.Verify(verifier, tablePos), 
			IMonsterCombatInteractionConfig_Union.IMonsterCombatInteractionWaterBoxStagnation => IMonsterCombatInteractionWaterBoxStagnationVerify.Verify(verifier, tablePos), 
			IMonsterCombatInteractionConfig_Union.IMonsterCombatInteractionFrequencyPaint => IMonsterCombatInteractionFrequencyPaintVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
