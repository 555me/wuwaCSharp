using System;
using System.Collections.Generic;
using Aki.Protocol;

public class GuessJokerAiSkillTriggerTask : GuessJokerTaskBase
{
	private readonly int SkillId;

	private readonly int SkillRemindCount;

	private bool IsStartCountDown;

	private float ThinkTime;

	public GuessJokerAiSkillTriggerTask(JokerGuessSkillTriggerAction data)
	{
		SkillId = data.JokerSkillId;
		SkillRemindCount = data.RemainingSkillNum;
	}

	protected override void OnExecute()
	{
		Log.Instance.Info((ELogModule)322, (ELogAuthor)79, $"Ai技能触发：{SkillId} 剩余次数：{SkillRemindCount}", default(ReadOnlySpan<(string, object)>));
		List<GuessJokerActionBase> list = new List<GuessJokerActionBase>();
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance?.GetGamePlayView();
		if (gamePlayView == null)
		{
			FinishTask();
			return;
		}
		gamePlayView.UpdateCurrentPlayer(EGuessJokerPlayerType.Ai);
		if (SkillId == 120801 || SkillId == 151001)
		{
			list.Add(new GuessJokerRoundStartTipAction(EGuessJokerPlayerType.Ai));
		}
		if (GuessJokerGamePlayModel.Instance.ShouldPlaySkillEffect(SkillId))
		{
			list.Add(new GuessJokerCallbackAction(() =>
			{
				IsStartCountDown = true;
				FinishTime = GuessJokerUtils.GetJokerParamConfig(EGuessJokerParamKey.GuessJokerAiSkillConsiderTime.ToString());
				gamePlayView.SetSkillProgress(EGuessJokerPlayerType.Ai, 0f);
				gamePlayView.ShowAiSkillProgress(isShow: true);
				gamePlayView.SetPositionPanelCardsDark(ECardPositionType.PlayerHand, isDark: true);
			}));
			GuessJokerGamePlayModel.Instance.PushPlotActions(new GuessJokerPlotAction[1]
			{
				new GuessJokerPlotAction(EGuessJokerPlayerType.Ai, EGuessJokerPlotTiming.TriggerSkill)
			});
		}
		if (list.Count > 0)
		{
			if (!GuessJokerGamePlayModel.Instance.ShouldPlaySkillEffect(SkillId))
			{
				list.Add(new GuessJokerCallbackAction(FinishTask));
			}
			GuessJokerGamePlayModel.Instance.PushActions(list);
		}
		else
		{
			FinishTask();
		}
	}

	protected override void OnTick(float deltaTime)
	{
		GuessJokerGamePlayView guessJokerGamePlayView = GuessJokerGamePlayModel.Instance?.GetGamePlayView();
		if (guessJokerGamePlayView != null && !(FinishTime <= 0f) && IsStartCountDown)
		{
			ThinkTime += deltaTime;
			float progress = ThinkTime / FinishTime;
			guessJokerGamePlayView.SetSkillProgress(EGuessJokerPlayerType.Ai, progress);
		}
	}

	protected override void OnComplete()
	{
		GuessJokerGamePlayView guessJokerGamePlayView = GuessJokerGamePlayModel.Instance?.GetGamePlayView();
		if (guessJokerGamePlayView != null)
		{
			guessJokerGamePlayView.ShowAiSkillProgress(isShow: false);
			guessJokerGamePlayView.SetPositionPanelCardsDark(ECardPositionType.PlayerHand, isDark: false);
		}
	}
}
