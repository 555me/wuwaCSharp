using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public static class TEffectConfigMonsterDeathVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TEffectConfigMonsterDeath)typeId switch
		{
			TEffectConfigMonsterDeath.IEffectConfigMonsterDeath => IEffectConfigMonsterDeathVerify.Verify(verifier, tablePos), 
			TEffectConfigMonsterDeath.IEffectConfigMonsterDeathGroup => IEffectConfigMonsterDeathGroupVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
