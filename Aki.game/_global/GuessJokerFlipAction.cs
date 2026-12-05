public class GuessJokerFlipAction : GuessJokerActionBase
{
	private readonly int CardId;

	private readonly bool IsShowFront;

	public GuessJokerFlipAction(int cardId, bool isShowFront)
	{
		CardId = cardId;
		IsShowFront = isShowFront;
	}

	protected override void OnStart()
	{
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		if (gamePlayView == null)
		{
			Done = true;
			return;
		}
		gamePlayView.GetCardItemById(CardId)?.CardFlip(IsShowFront);
		Done = true;
	}
}
