using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IEnterDungeon_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEnterDungeon_Union)typeId switch
		{
			IEnterDungeon_Union.IEnterDungeon => IEnterDungeonVerify.Verify(verifier, tablePos), 
			IEnterDungeon_Union.IEnterDungeonIdCondition => IEnterDungeonIdConditionVerify.Verify(verifier, tablePos), 
			IEnterDungeon_Union.IEnterDungeonSubTypeCondition => IEnterDungeonSubTypeConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
