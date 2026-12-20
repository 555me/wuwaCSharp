using System;

public class GuessJokerStageFsm : GuessJokerFsmBase<EGuessJokerCardStateType, GuessJokerStageBase>
{
	protected override void InitStateInstance()
	{
		CurrentStateType = EGuessJokerCardStateType.None;
		RegisterState(EGuessJokerCardStateType.GameStart, new GuessJokerGameStartStage(this));
		RegisterState(EGuessJokerCardStateType.DealCards, new GuessJokerDealCardStage(this));
		RegisterState(EGuessJokerCardStateType.FlipCoin, new GuessJokerFlipCoinStage(this));
		RegisterState(EGuessJokerCardStateType.RoundPlay, new GuessJokerRoundPlayStage(this));
		RegisterState(EGuessJokerCardStateType.SettleStage, new GuessJokerSettleStage(this));
		RegisterState(EGuessJokerCardStateType.GameExit, new GuessJokerGameExitStage(this));
	}

	protected override bool CheckCanChangeState(EGuessJokerCardStateType curStateType, EGuessJokerCardStateType nextStateType)
	{
		if (!GuessJokerDefine.GetGuessJokerCardStageTransitionMap().TryGetValue(curStateType, out EGuessJokerCardStateType[] value) || value == null || Array.IndexOf(value, nextStateType) < 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("curStateType", curStateType);
			buffer[1] = ("nextStateType", nextStateType);
			instance.Error((ELogModule)325, (ELogAuthor)79, "GuessJokerStageFsm 检查状态转换失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return true;
	}
}
