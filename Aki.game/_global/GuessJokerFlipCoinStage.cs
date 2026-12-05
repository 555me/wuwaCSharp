public class GuessJokerFlipCoinStage : GuessJokerStageBase
{
	public GuessJokerFlipCoinStage(GuessJokerStageFsm stageFsm)
		: base(stageFsm)
	{
	}

	protected override void OnEnter()
	{
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		if (gamePlayView != null)
		{
			gamePlayView.ShowFlipCoinEffect(isShow: true, () =>
			{
				gamePlayView.SetFlipCoinClickEnable();
			});
		}
	}
}
