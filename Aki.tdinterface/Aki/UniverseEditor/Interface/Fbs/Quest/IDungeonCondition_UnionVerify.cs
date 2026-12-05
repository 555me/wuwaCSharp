using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IDungeonCondition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDungeonCondition_Union)typeId switch
		{
			IDungeonCondition_Union.IDungeonCondition => IDungeonConditionVerify.Verify(verifier, tablePos), 
			IDungeonCondition_Union.IDungeonIdCondition => IDungeonIdConditionVerify.Verify(verifier, tablePos), 
			IDungeonCondition_Union.IDungeonSubTypeCondition => IDungeonSubTypeConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
