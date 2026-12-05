public class GuessJokerRoundStartTipAction : GuessJokerActionBase
{
	private readonly EGuessJokerPlayerType PlayerType;

	public GuessJokerRoundStartTipAction(EGuessJokerPlayerType playerType)
	{
		PlayerType = playerType;
	}

	protected override void OnStart()
	{
		GuessJokerGamePlayModel instance = GuessJokerGamePlayModel.Instance;
		if (instance != null && instance.HasShownRoundStartTip(PlayerType))
		{
			Done = true;
			return;
		}
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		if (gamePlayView == null)
		{
			Done = true;
			return;
		}
		GuessJokerGamePlayModel.Instance.MarkRoundStartTipShown(PlayerType);
		gamePlayView.ShowPlayerRoundStartTip(PlayerType, () =>
		{
			Done = true;
		});
	}
}
