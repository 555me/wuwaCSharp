using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TEnterDungeonVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TEnterDungeon)typeId switch
		{
			TEnterDungeon.IEnterDungeonIdCondition => IEnterDungeonIdConditionVerify.Verify(verifier, tablePos), 
			TEnterDungeon.IEnterDungeonSubTypeCondition => IEnterDungeonSubTypeConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
