using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IMonsterShowOnDeathConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMonsterShowOnDeathConfig_Union)typeId switch
		{
			IMonsterShowOnDeathConfig_Union.IMonsterShowOnDeathConfig => IMonsterShowOnDeathConfigVerify.Verify(verifier, tablePos), 
			IMonsterShowOnDeathConfig_Union.IMonsterShowOnDeathEffect => IMonsterShowOnDeathEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
