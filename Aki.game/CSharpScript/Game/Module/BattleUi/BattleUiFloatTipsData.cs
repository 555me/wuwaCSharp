using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiFloatTipsData
{
	private const float MIN_VALID_TIME = 0.1f;

	private readonly List<BattleUiFloatTip> Tips = new List<BattleUiFloatTip>();

	public BattleUiFloatTip? CurTip;

	public void Init()
	{
	}

	public void OnLeaveLevel()
	{
		CurTip = null;
		Tips.Clear();
	}

	public void Clear()
	{
	}

	public BattleUiFloatTip? GetNextFloatTip()
	{
		BattleUiFloatTip battleUiFloatTip = default;
		while (ListExtensions.TryPop<BattleUiFloatTip>((IList<BattleUiFloatTip>)Tips, ref battleUiFloatTip))
		{
			if (!CheckIsExpired(battleUiFloatTip))
			{
				return battleUiFloatTip;
			}
		}
		return null;
	}

	public void PlayNormalFloatTip(string textKey, float duration)
	{
		BattleUiFloatTip tip = new BattleUiFloatTip
		{
			Type = EBattleUiFloatTip.Normal,
			TextKey = textKey,
			EndTime = (float)Time.Instance.WorldTimeSeconds + duration
		};
		AddNewFloatTip(tip);
	}

	public void PlayCountdownFloatTip(string textKey, float duration, float countdown)
	{
		BattleUiFloatTip tip = new BattleUiFloatTip
		{
			Type = EBattleUiFloatTip.Countdown,
			TextKey = textKey,
			EndTime = (float)Time.Instance.WorldTimeSeconds + duration,
			CountdownEndTime = (float)Time.Instance.WorldTimeSeconds + countdown
		};
		AddNewFloatTip(tip);
	}

	public void AddNewFloatTip(BattleUiFloatTip tip)
	{
		if (CurTip == null)
		{
			CurTip = tip;
		}
		else
		{
			Tips.Add(CurTip);
			CurTip = tip;
		}
		if (!UiManager.Instance.IsViewOpen(EUiViewName.BattleFloatTipsView))
		{
			UiManager.Instance.OpenView(EUiViewName.BattleFloatTipsView);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.BattleUiFloatTipUpdate);
		}
	}

	public bool CheckIsExpired(BattleUiFloatTip tip)
	{
		return tip.EndTime - (float)Time.Instance.WorldTimeSeconds < 0.1f;
	}
}
