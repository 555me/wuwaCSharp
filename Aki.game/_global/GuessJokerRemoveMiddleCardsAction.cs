public class GuessJokerRemoveMiddleCardsAction : GuessJokerActionBase
{
	public GuessJokerRemoveMiddleCardsAction(float duration = 0f)
	{
		if (duration != 0f)
		{
			Duration = duration;
		}
		else
		{
			Duration = GuessJokerUtils.GetJokerParamConfig(EGuessJokerParamKey.GuessJokerCardRemoveTime.ToString());
		}
	}

	protected override void OnStart()
	{
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		if (gamePlayView == null)
		{
			Done = true;
			return;
		}
		gamePlayView.RemoveCardFromMiddleArea(() =>
		{
			if (GuessJokerGamePlayModel.Instance.CheckBlankCardDisable())
			{
				gamePlayView.SetBlankCardDisable();
			}
			Done = true;
		});
	}
}
