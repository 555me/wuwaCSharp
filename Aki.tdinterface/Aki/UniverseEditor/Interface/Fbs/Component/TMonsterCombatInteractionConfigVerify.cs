using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TMonsterCombatInteractionConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMonsterCombatInteractionConfig)typeId switch
		{
			TMonsterCombatInteractionConfig.IMonsterCombatInteractionFrequencyPaint => IMonsterCombatInteractionFrequencyPaintVerify.Verify(verifier, tablePos), 
			TMonsterCombatInteractionConfig.IMonsterCombatInteractionWaterBoxStagnation => IMonsterCombatInteractionWaterBoxStagnationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
