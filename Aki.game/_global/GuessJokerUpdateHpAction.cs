public class GuessJokerUpdateHpAction : GuessJokerActionBase
{
	public EGuessJokerPlayerType PlayerType = EGuessJokerPlayerType.Ai;

	public int Hp;

	public GuessJokerUpdateHpAction(EGuessJokerPlayerType playerType, int hp)
	{
		PlayerType = playerType;
		Hp = hp;
	}

	protected override void OnStart()
	{
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		if (gamePlayView == null)
		{
			Done = true;
			return;
		}
		gamePlayView.UpdateHp(PlayerType, () =>
		{
			Done = true;
		});
	}
}
