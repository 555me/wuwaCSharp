using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IExecBattleActionType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IExecBattleActionType_Union)typeId switch
		{
			IExecBattleActionType_Union.IExecBattleActionType => IExecBattleActionTypeVerify.Verify(verifier, tablePos), 
			IExecBattleActionType_Union.ISetBattleTags => ISetBattleTagsVerify.Verify(verifier, tablePos), 
			IExecBattleActionType_Union.ISendBattleEvents => ISendBattleEventsVerify.Verify(verifier, tablePos), 
			IExecBattleActionType_Union.ISendBattleEventsForMonsterSummon => ISendBattleEventsForMonsterSummonVerify.Verify(verifier, tablePos), 
			IExecBattleActionType_Union.ISetMonsterMoveTarget => ISetMonsterMoveTargetVerify.Verify(verifier, tablePos), 
			IExecBattleActionType_Union.IExitMonsterMoveTarget => IExitMonsterMoveTargetVerify.Verify(verifier, tablePos), 
			IExecBattleActionType_Union.ISetMonsterMoveWithSpline => ISetMonsterMoveWithSplineVerify.Verify(verifier, tablePos), 
			IExecBattleActionType_Union.IExitMonsterMoveWithSpline => IExitMonsterMoveWithSplineVerify.Verify(verifier, tablePos), 
			IExecBattleActionType_Union.IAiAssistCharacterMoveToPoint => IAiAssistCharacterMoveToPointVerify.Verify(verifier, tablePos), 
			IExecBattleActionType_Union.IAiAssistCharacterStopMoveToPoint => IAiAssistCharacterStopMoveToPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
