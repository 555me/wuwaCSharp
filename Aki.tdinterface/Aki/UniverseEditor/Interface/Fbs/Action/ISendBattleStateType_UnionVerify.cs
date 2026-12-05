using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISendBattleStateType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISendBattleStateType_Union)typeId switch
		{
			ISendBattleStateType_Union.ISendBattleStateType => ISendBattleStateTypeVerify.Verify(verifier, tablePos), 
			ISendBattleStateType_Union.INotifyMonsterPerception => INotifyMonsterPerceptionVerify.Verify(verifier, tablePos), 
			ISendBattleStateType_Union.ISetBattleTag => ISetBattleTagVerify.Verify(verifier, tablePos), 
			ISendBattleStateType_Union.INotifyMonsterPlayStandbyTags => INotifyMonsterPlayStandbyTagsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
