using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPasserbyNpcSpawnBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPasserbyNpcSpawnBase_Union)typeId switch
		{
			IPasserbyNpcSpawnBase_Union.IPasserbyNpcSpawnBase => IPasserbyNpcSpawnBaseVerify.Verify(verifier, tablePos), 
			IPasserbyNpcSpawnBase_Union.IPasserbyNpcFixIntervalSpawn => IPasserbyNpcFixIntervalSpawnVerify.Verify(verifier, tablePos), 
			IPasserbyNpcSpawnBase_Union.IPasserbyNpcOnceOnConditionMetSpawn => IPasserbyNpcOnceOnConditionMetSpawnVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
