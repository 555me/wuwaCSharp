using CSharpScript.Game.Ui;

public class GuessJokerSettleStage : GuessJokerStageBase
{
	public GuessJokerSettleStage(GuessJokerStageFsm stageFsm)
		: base(stageFsm)
	{
	}

	protected override void OnEnter()
	{
		bool flag = GuessJokerGamePlayModel.Instance.GetWinner() == EGuessJokerPlayerType.Ai;
		EGuessJokerPlotTiming timing = (flag ? EGuessJokerPlotTiming.Win : EGuessJokerPlotTiming.Lose);
		EUiViewName name = (flag ? EUiViewName.GuessJokerSettleFailView : EUiViewName.GuessJokerSettleWinView);
		UiManager.Instance.OpenView(name, null, (bool _, int _) =>
		{
			GuessJokerGamePlayModel.Instance.PushPlotActions(new GuessJokerPlotAction[1]
			{
				new GuessJokerPlotAction(EGuessJokerPlayerType.Ai, timing)
			});
		});
		GuessJokerGamePlayModel.Instance.SettleGameClear();
	}
}
