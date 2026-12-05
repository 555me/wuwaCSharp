using Aki.Protocol;

public class GuessJokerSettleTask : GuessJokerTaskBase
{
	public GuessJokerSettleTask(JokerGuessActor winner)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuessJokerGamePlayModel.Instance.SetWinner(winner);
	}

	protected override void OnExecute()
	{
		GuessJokerGamePlayModel.Instance.ChangeState(EGuessJokerCardStateType.SettleStage);
		FinishTask();
	}
}
