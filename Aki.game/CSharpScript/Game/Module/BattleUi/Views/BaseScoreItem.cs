using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BaseScoreItem : BattleChildView
{
	public bool IsScoreEnable;

	protected override void OnStart()
	{
		foreach (var (scoreId, flag2) in BattleScoreModel.Instance.GetScoreEnableMap())
		{
			if (flag2 && IsValidScore(scoreId))
			{
				IsScoreEnable = true;
				break;
			}
		}
		EventSystem.Instance.Add<int, int>(EEventName.BattleScoreChanged, BattleScoreChanged);
		EventSystem.Instance.Add<int, bool>(EEventName.BattleScoreEnableChanged, BattleScoreEnableChanged);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.BattleScoreChanged, (Delegate)new Action<int, int>(BattleScoreChanged));
		EventSystem.Instance.Remove(EEventName.BattleScoreEnableChanged, (Delegate)new Action<int, bool>(BattleScoreEnableChanged));
	}

	public virtual void OnShowFirstTime()
	{
		if (IsScoreEnable)
		{
			ShowScore();
		}
	}

	public virtual void OnTick(float delta)
	{
	}

	public virtual bool IsValidScore(int scoreId)
	{
		return false;
	}

	private void BattleScoreChanged(int scoreId, int score)
	{
		if (IsValidScore(scoreId))
		{
			OnBattleScoreChanged(scoreId, score);
		}
	}

	private void BattleScoreEnableChanged(int scoreId, bool enable)
	{
		if (IsValidScore(scoreId))
		{
			OnBattleScoreEnableChanged(scoreId, enable);
		}
	}

	protected virtual void OnBattleScoreChanged(int scoreId, int score)
	{
	}

	protected virtual void OnBattleScoreEnableChanged(int scoreId, bool enable)
	{
		if (IsScoreEnable != enable)
		{
			IsScoreEnable = enable;
			if (enable)
			{
				ShowScore();
			}
			else
			{
				HideScore();
			}
		}
	}

	public virtual void ShowScore()
	{
		IsScoreEnable = true;
	}

	public virtual void HideScore()
	{
		IsScoreEnable = false;
	}
}
