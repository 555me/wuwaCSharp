using System;
using System.Collections.Generic;
using Aki.Protocol;

public class GuessJokerUpdateHpTask : GuessJokerTaskBase
{
	public EGuessJokerPlayerType PlayerType = EGuessJokerPlayerType.Ai;

	public int Hp;

	public GuessJokerUpdateHpTask(JokerGuessHpAction data)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		PlayerType = GuessJokerUtils.ServerPlayerTransToClient(data.Actor);
		Hp = data.HealthHp;
	}

	protected override void OnExecute()
	{
		GuessJokerGamePlayModel.Instance.UpdateHp(PlayerType, Hp);
		List<GuessJokerActionBase> list = new List<GuessJokerActionBase>();
		list.Add(new GuessJokerUpdateHpAction(PlayerType, Hp));
		if (Hp == 0)
		{
			GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
			list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
			{
				gamePlayView.ShowWinLoseReasonTip(PlayerType, "GuessJoker_HpZeroTipText", isGood: false, complete);
			}));
		}
		list.Add(new GuessJokerCallbackAction(FinishTask));
		GuessJokerGamePlayModel.Instance.PushActions(list);
	}
}
