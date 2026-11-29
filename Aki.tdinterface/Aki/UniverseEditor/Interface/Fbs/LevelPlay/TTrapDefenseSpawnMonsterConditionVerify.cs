using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class TTrapDefenseSpawnMonsterConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTrapDefenseSpawnMonsterCondition)typeId switch
		{
			TTrapDefenseSpawnMonsterCondition.ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion => ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletionVerify.Verify(verifier, tablePos), 
			TTrapDefenseSpawnMonsterCondition.ITrapDefenseSpawnMonsterConditionCompleted => ITrapDefenseSpawnMonsterConditionCompletedVerify.Verify(verifier, tablePos), 
			TTrapDefenseSpawnMonsterCondition.ITrapDefenseSpawnMonsterConditionOpen => ITrapDefenseSpawnMonsterConditionOpenVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
