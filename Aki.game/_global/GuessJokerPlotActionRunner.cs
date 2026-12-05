using System;
using System.Collections.Generic;

public class GuessJokerPlotActionRunner
{
	protected readonly List<GuessJokerPlotAction> Queue = new List<GuessJokerPlotAction>();

	protected GuessJokerPlotAction? CurrentAction;

	private readonly Dictionary<string, long> PlotCdMap = new Dictionary<string, long>();

	private readonly HashSet<string> ExecutingTimings = new HashSet<string>();

	private bool CurrentActionCdUpdated;

	private readonly Dictionary<GuessJokerPlotAction, long> ActionEnqueueTimeMap = new Dictionary<GuessJokerPlotAction, long>();

	public void PushPlotActions(IReadOnlyList<GuessJokerPlotAction> actions)
	{
		for (int i = 0; i < actions.Count; i++)
		{
			PushPlotAction(actions[i]);
		}
	}

	private void PushPlotAction(GuessJokerPlotAction action)
	{
		EGuessJokerPlotTiming timing = action.Timing;
		if (CurrentAction != null && CurrentAction.CanHardCut && action.CanHardCut)
		{
			Log.Instance.Warn((ELogModule)322, (ELogAuthor)79, $"猜鬼牌剧情 - PlotActionRunner.PushPlotAction.硬切：打断当前plot {CurrentAction.PlotId}，执行新plot {action.PlotId}", default(ReadOnlySpan<(string, object)>));
			InterruptCurrentAction();
			CurrentAction = action;
			CurrentAction.Start();
			return;
		}
		bool flag = IsPlotInQueue(timing, action.PlayerType);
		bool flag2 = IsPlotExecuting(timing, action.PlayerType);
		bool flag3 = IsPlotInCd(timing, action.PlayerType);
		if (!(flag | flag2 | flag3))
		{
			ActionEnqueueTimeMap[action] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			Queue.Add(action);
		}
	}

	private void InterruptCurrentAction()
	{
		if (CurrentAction != null)
		{
			GuessJokerPlotAction currentAction = CurrentAction;
			EGuessJokerPlotTiming timing = currentAction.Timing;
			EGuessJokerPlayerType playerType = currentAction.PlayerType;
			string timingKey = GetTimingKey(timing, playerType);
			ExecutingTimings.Remove(timingKey);
			CurrentActionCdUpdated = false;
			ActionEnqueueTimeMap.Remove(currentAction);
			OnActionDone(currentAction);
			currentAction.Finish();
			CurrentAction = null;
		}
	}

	private bool IsPlotInQueue(EGuessJokerPlotTiming timing, EGuessJokerPlayerType playerType)
	{
		for (int i = 0; i < Queue.Count; i++)
		{
			GuessJokerPlotAction guessJokerPlotAction = Queue[i];
			if (guessJokerPlotAction != null && !guessJokerPlotAction.IsDone() && guessJokerPlotAction.Timing == timing && guessJokerPlotAction.PlayerType == playerType)
			{
				return true;
			}
		}
		return false;
	}

	private string GetTimingKey(EGuessJokerPlotTiming timing, EGuessJokerPlayerType playerType)
	{
		return $"{timing}_{playerType}";
	}

	private bool IsPlotExecuting(EGuessJokerPlotTiming timing, EGuessJokerPlayerType playerType)
	{
		string timingKey = GetTimingKey(timing, playerType);
		return ExecutingTimings.Contains(timingKey);
	}

	private bool IsPlotInCd(EGuessJokerPlotTiming timing, EGuessJokerPlayerType playerType)
	{
		string timingKey = GetTimingKey(timing, playerType);
		if (!PlotCdMap.TryGetValue(timingKey, out var value))
		{
			return false;
		}
		return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() < value;
	}

	private void UpdateCd(GuessJokerPlotAction action, EGuessJokerPlotTiming timing)
	{
		float cd = action.Cd;
		if (cd > 0f)
		{
			string timingKey = GetTimingKey(timing, action.PlayerType);
			PlotCdMap[timingKey] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + (long)cd;
		}
	}

	public void Tick(float delta)
	{
		if (CurrentAction == null && Queue.Count > 0)
		{
			CurrentAction = GetNextAction();
			if (CurrentAction != null)
			{
				CurrentAction.Start();
			}
		}
		if (CurrentAction != null)
		{
			CurrentAction.Tick(delta);
			GuessJokerPlotAction currentAction = CurrentAction;
			EGuessJokerPlotTiming timing = currentAction.Timing;
			EGuessJokerPlayerType playerType = currentAction.PlayerType;
			string timingKey = GetTimingKey(timing, playerType);
			if (!ExecutingTimings.Contains(timingKey))
			{
				ExecutingTimings.Add(timingKey);
			}
			if (!CurrentActionCdUpdated && !currentAction.IsInDelay)
			{
				UpdateCd(currentAction, timing);
				CurrentActionCdUpdated = true;
			}
			if (CurrentAction.IsDone())
			{
				OnActionDone(CurrentAction);
				CurrentAction.Finish();
				CurrentAction = null;
			}
		}
	}

	protected GuessJokerPlotAction? GetNextAction()
	{
		GuessJokerPlotAction result = null;
		while (Queue.Count > 0)
		{
			GuessJokerPlotAction guessJokerPlotAction = Queue[0];
			Queue.RemoveAt(0);
			if (guessJokerPlotAction == null)
			{
				break;
			}
			if (!ActionEnqueueTimeMap.TryGetValue(guessJokerPlotAction, out var value))
			{
				result = guessJokerPlotAction;
				break;
			}
			ActionEnqueueTimeMap.Remove(guessJokerPlotAction);
			float waitDeleteTime = guessJokerPlotAction.WaitDeleteTime;
			if (waitDeleteTime <= 0f)
			{
				result = guessJokerPlotAction;
				break;
			}
			if ((float)(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - value) < waitDeleteTime)
			{
				result = guessJokerPlotAction;
				break;
			}
		}
		return result;
	}

	protected void OnActionDone(GuessJokerPlotAction action)
	{
		EGuessJokerPlotTiming timing = action.Timing;
		EGuessJokerPlayerType playerType = action.PlayerType;
		string timingKey = GetTimingKey(timing, playerType);
		ExecutingTimings.Remove(timingKey);
		CurrentActionCdUpdated = false;
	}

	public void Destroy()
	{
		if (CurrentAction != null)
		{
			CurrentAction.Finish();
			CurrentAction = null;
		}
		PlotCdMap.Clear();
		ExecutingTimings.Clear();
		CurrentActionCdUpdated = false;
		Queue.Clear();
	}
}
