public class GuessJokerDealCardStage : GuessJokerStageBase
{
	public GuessJokerDealCardStage(GuessJokerStageFsm stageFsm)
		: base(stageFsm)
	{
	}

	protected override void OnEnter()
	{
		GuessJokerGamePlayModel.Instance.GetGamePlayView()?.DealCards(() =>
		{
			GuessJokerGamePlayModel instance = GuessJokerGamePlayModel.Instance;
			if (instance == null || !instance.IsExit)
			{
				GuessJokerGamePlayModel.Instance.ChangeState(EGuessJokerCardStateType.FlipCoin);
			}
		});
	}
}
