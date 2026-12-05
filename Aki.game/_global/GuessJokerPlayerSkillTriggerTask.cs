using System;
using Aki.Protocol;

public class GuessJokerPlayerSkillTriggerTask : GuessJokerTaskBase
{
	private readonly int SkillId;

	private readonly int SkillRemindCount;

	private bool HasPlayerChosen;

	private bool IsAutoAbandoning;

	private float ThinkTime;

	public GuessJokerPlayerSkillTriggerTask(JokerGuessSkillTriggerAction data)
	{
		TaskType = EGuessJokerTaskType.Interactive;
		SkillId = data.JokerSkillId;
		SkillRemindCount = data.RemainingSkillNum;
		HasPlayerChosen = false;
		FinishTime = GuessJokerUtils.GetJokerParamConfig(EGuessJokerParamKey.GuessJokerPlayerSkillConsiderTime.ToString());
	}

	protected override void OnExecute()
	{
		Log.Instance.Info((ELogModule)322, (ELogAuthor)79, $"玩家技能触发：{SkillId} 剩余次数：{SkillRemindCount}", default(ReadOnlySpan<(string, object)>));
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		if (gamePlayView == null)
		{
			FinishTask();
			return;
		}
		GuessJokerGamePlayModel.Instance.SetNpcEnterInteractiveStage(isInteractive: true);
		gamePlayView.SetCurrentSkillInfo(SkillId, SkillRemindCount);
		gamePlayView.ShowSkillInteractivePanel(isActive: true);
		gamePlayView.SetSkillProgress(EGuessJokerPlayerType.Me, 0f);
		GuessJokerController controller = GuessJokerController.Instance;
		gamePlayView.SetPlayerSkillRequestCallback((bool isUse) =>
		{
			if (IsFinished() || IsAutoAbandoning)
			{
				Log.Instance.Warn((ELogModule)322, (ELogAuthor)79, "任务已完成或正在自动放弃，忽略玩家点击", default(ReadOnlySpan<(string, object)>));
			}
			else if (!CanSendRequest())
			{
				Log.Instance.Warn((ELogModule)322, (ELogAuthor)79, "技能请求进行中，忽略重复点击", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				SetRequestFinished(isFinished: true);
				controller.JokerGuessUseSkillRequest(SkillId, isUse, () =>
				{
					HasPlayerChosen = true;
					gamePlayView.ShowSkillInteractivePanel(isActive: false);
					FinishTask();
				});
			}
		});
		GuessJokerGamePlayModel.Instance.PushPlotActions(new GuessJokerPlotAction[1]
		{
			new GuessJokerPlotAction(EGuessJokerPlayerType.Me, EGuessJokerPlotTiming.TriggerSkill)
		});
	}

	protected override void OnTick(float deltaTime)
	{
		GuessJokerGamePlayView guessJokerGamePlayView = GuessJokerGamePlayModel.Instance?.GetGamePlayView();
		if (guessJokerGamePlayView != null && !(FinishTime <= 0f))
		{
			ThinkTime += deltaTime;
			float progress = Math.Min(1f, ThinkTime / FinishTime);
			guessJokerGamePlayView.SetSkillProgress(EGuessJokerPlayerType.Me, progress);
		}
	}

	protected override void OnComplete()
	{
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance?.GetGamePlayView();
		if (gamePlayView != null)
		{
			IsAutoAbandoning = true;
			if (!HasPlayerChosen)
			{
				GuessJokerController.Instance.JokerGuessUseSkillRequest(SkillId, isUse: false, () =>
				{
					gamePlayView.ShowSkillInteractivePanel(isActive: false);
					gamePlayView.SetSkillProgress(EGuessJokerPlayerType.Me, 0f);
				});
			}
			else
			{
				gamePlayView.ShowSkillInteractivePanel(isActive: false);
				gamePlayView.SetSkillProgress(EGuessJokerPlayerType.Me, 0f);
			}
		}
		GuessJokerGamePlayModel.Instance.SetNpcEnterInteractiveStage(isInteractive: false);
	}
}
