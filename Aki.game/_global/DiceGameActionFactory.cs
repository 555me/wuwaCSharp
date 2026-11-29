using Aki.Protocol;

internal class DiceGameActionFactory
{
	internal virtual DiceGameActionBase? Create(DiceGameMatchActionMsg message)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected I4, but got Unknown
		DiceGameMatchActionType actionType = message.ActionType;
		return (int)actionType switch
		{
			0 => (DiceGameActionBase?)new DiceGameRollAction(message), 
			1 => new DiceGameGrabAction(message), 
			2 => new DiceGameContinueAction(message), 
			3 => new DiceGameBankAction(message), 
			4 => new DiceGameHotDiceAction(message), 
			5 => new DiceGameFarkleAction(message), 
			6 => new DiceGameEffectAction(message), 
			7 => new DiceGameAttackAction(message), 
			8 => new DiceGameEmojiAction(message), 
			9 => new DiceGameTurnSwitchAction(message), 
			10 => new DiceGameLegalGrabChangeAction(message), 
			11 => new DiceGameDirectDamageAction(message), 
			12 => new DiceGameUpdateBadgeMarkAction(message), 
			13 => new DiceGameMarkActivateAction(message), 
			14 => new DiceGameMarkExpireAction(message), 
			15 => new DiceGameUpdateScoreAction(message), 
			16 => new DiceGameSetDirectDamageDiceAction(message), 
			17 => new DiceGameDiceLessScoreAction(message), 
			18 => new DiceGameAddDiceEntityAction(message), 
			19 => new DiceGameRefreshDiceAction(message), 
			20 => new DiceGameChangeDiceFaceAction(message), 
			22 => new DiceGameBadgeTrialTaskUpdateAction(message), 
			21 => new DiceGameRemoveDiceEntityAction(message), 
			23 => new DiceGameOneLineAction(message), 
			24 => new DiceGameDiceModelEffectAction(message), 
			25 => new DiceGameSettleBonusChangeAction(message), 
			26 => new DiceGameRecoverHpAction(message), 
			27 => new DiceGameEntityActivateAction(message), 
			28 => new DiceGameWeatherCounterAction(message), 
			29 => new DiceGameSelectionLegalAction(message), 
			30 => new DiceGameLockEntityAction(message), 
			31 => new DiceGameWantedDamageAction(message), 
			32 => new DiceGameEntityPreActivateAction(message), 
			33 => new DiceGameMatchGuideAction(message), 
			_ => null, 
		};
	}
}
