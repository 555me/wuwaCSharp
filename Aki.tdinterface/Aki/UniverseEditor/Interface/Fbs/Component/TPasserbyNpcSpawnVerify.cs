using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TPasserbyNpcSpawnVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPasserbyNpcSpawn)typeId switch
		{
			TPasserbyNpcSpawn.IPasserbyNpcFixIntervalSpawn => IPasserbyNpcFixIntervalSpawnVerify.Verify(verifier, tablePos), 
			TPasserbyNpcSpawn.IPasserbyNpcOnceOnConditionMetSpawn => IPasserbyNpcOnceOnConditionMetSpawnVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
