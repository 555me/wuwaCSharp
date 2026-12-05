using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TExecBattleOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TExecBattleOption)typeId switch
		{
			TExecBattleOption.IAiAssistCharacterMoveToPoint => IAiAssistCharacterMoveToPointVerify.Verify(verifier, tablePos), 
			TExecBattleOption.IAiAssistCharacterStopMoveToPoint => IAiAssistCharacterStopMoveToPointVerify.Verify(verifier, tablePos), 
			TExecBattleOption.IExitMonsterMoveTarget => IExitMonsterMoveTargetVerify.Verify(verifier, tablePos), 
			TExecBattleOption.IExitMonsterMoveWithSpline => IExitMonsterMoveWithSplineVerify.Verify(verifier, tablePos), 
			TExecBattleOption.ISendBattleEvents => ISendBattleEventsVerify.Verify(verifier, tablePos), 
			TExecBattleOption.ISendBattleEventsForMonsterSummon => ISendBattleEventsForMonsterSummonVerify.Verify(verifier, tablePos), 
			TExecBattleOption.ISetBattleTags => ISetBattleTagsVerify.Verify(verifier, tablePos), 
			TExecBattleOption.ISetMonsterMoveTarget => ISetMonsterMoveTargetVerify.Verify(verifier, tablePos), 
			TExecBattleOption.ISetMonsterMoveWithSpline => ISetMonsterMoveWithSplineVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
