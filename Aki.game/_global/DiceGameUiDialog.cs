using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;

internal static class DiceGameUiDialog
{
	internal static void Confirm(string title, string body, Action onConfirm, Action? onCancel = null, EDiceGameConfirmId notShowAgainId = EDiceGameConfirmId.None, bool dismissInvokesCancel = true)
	{
		if (notShowAgainId != EDiceGameConfirmId.None && DiceGameModel.Instance.NotShowAgainConfirmIds.Contains(notShowAgainId))
		{
			onConfirm();
			return;
		}
		UiManager.Instance.CloseView(EUiViewName.DiceGameTipsView);
		UiManager.Instance.CloseView(EUiViewName.DiceGameBattleTipsView);
		UiManager.Instance.CloseView(EUiViewName.DiceGameWeatherView);
		UiManager.Instance.CloseView(EUiViewName.DiceGameRulesView);
		UiManager.Instance.CloseView(EUiViewName.DiceGameEmoteView);
		if (!UiManager.Instance.IsViewOpen(EUiViewName.DiceGameConfirmView))
		{
			UiManager.Instance.OpenView(EUiViewName.DiceGameConfirmView, new DiceGameConfirmData(title, body, onConfirm, onCancel, notShowAgainId, dismissInvokesCancel));
		}
	}

	internal static void OpenDropTips(IReadOnlyList<TItem> items, int selectedIndex)
	{
		if (selectedIndex < 0 || selectedIndex >= items.Count)
		{
			return;
		}
		List<int> list = new List<int>(items.Count);
		foreach (TItem item in items)
		{
			list.Add(item.ItemData.ItemId);
		}
		DiceGameTipsView.OpenItems(list, EDiceGameTipsSource.RewardPreview, selectedIndex);
	}

	internal static void OpenRewardTips(IReadOnlyList<RewardItemData> items, int selectedIndex)
	{
		List<int> list = new List<int>(items.Count);
		foreach (RewardItemData item in items)
		{
			list.Add(item.ConfigId);
		}
		DiceGameTipsView.OpenItems(list, EDiceGameTipsSource.RewardPreview, selectedIndex);
	}
}
