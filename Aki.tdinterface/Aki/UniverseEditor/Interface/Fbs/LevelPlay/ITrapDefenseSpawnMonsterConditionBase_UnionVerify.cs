using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class ITrapDefenseSpawnMonsterConditionBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITrapDefenseSpawnMonsterConditionBase_Union)typeId switch
		{
			ITrapDefenseSpawnMonsterConditionBase_Union.ITrapDefenseSpawnMonsterConditionBase => ITrapDefenseSpawnMonsterConditionBaseVerify.Verify(verifier, tablePos), 
			ITrapDefenseSpawnMonsterConditionBase_Union.ITrapDefenseSpawnMonsterConditionCompleted => ITrapDefenseSpawnMonsterConditionCompletedVerify.Verify(verifier, tablePos), 
			ITrapDefenseSpawnMonsterConditionBase_Union.ITrapDefenseSpawnMonsterConditionOpen => ITrapDefenseSpawnMonsterConditionOpenVerify.Verify(verifier, tablePos), 
			ITrapDefenseSpawnMonsterConditionBase_Union.ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion => ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
