using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IQuestPreConditionDungeonBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IQuestPreConditionDungeonBase_Union)typeId switch
		{
			IQuestPreConditionDungeonBase_Union.IQuestPreConditionDungeonBase => IQuestPreConditionDungeonBaseVerify.Verify(verifier, tablePos), 
			IQuestPreConditionDungeonBase_Union.IQuestPreConditionDungeonId => IQuestPreConditionDungeonIdVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
