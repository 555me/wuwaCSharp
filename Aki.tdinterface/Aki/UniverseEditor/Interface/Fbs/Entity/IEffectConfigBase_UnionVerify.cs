using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public static class IEffectConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEffectConfigBase_Union)typeId switch
		{
			IEffectConfigBase_Union.IEffectConfigBase => IEffectConfigBaseVerify.Verify(verifier, tablePos), 
			IEffectConfigBase_Union.IEffectConfigMonsterDeath => IEffectConfigMonsterDeathVerify.Verify(verifier, tablePos), 
			IEffectConfigBase_Union.IEffectConfigMonsterDeathGroup => IEffectConfigMonsterDeathGroupVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
