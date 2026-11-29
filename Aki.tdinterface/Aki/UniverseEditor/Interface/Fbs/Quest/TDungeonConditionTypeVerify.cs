using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TDungeonConditionTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TDungeonConditionType)typeId switch
		{
			TDungeonConditionType.IDungeonIdCondition => IDungeonIdConditionVerify.Verify(verifier, tablePos), 
			TDungeonConditionType.IDungeonSubTypeCondition => IDungeonSubTypeConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
