using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

namespace CSharpScript.Game.Module.PhantomArena.Prepare;

public interface IPhantomArenaDeckBuilderTabViewModel : IPhantomArenaTabViewModelBase
{
	Dictionary<int, int> QuicklyBuildDeckUseTimes { get; set; }

	int LastQuicklyBuildId { get; set; }

	Action<string> SetViewTitle { get; set; }

	Action<string> SetViewIcon { get; set; }

	Action<int> SetViewHelpId { get; set; }

	Action<bool> SetViewHelpBtnActive { get; set; }

	DeckInfo? GetCurEditDeck();

	bool CheckCurEditDeckHasChange();

	PhantomArenaMainViewSwitchItem? GetSwitchItem();

	void UpdateEditableDeckList();

	void SetOverrideCloseFunc(Action func);

	void ResetOverrideCloseFunc();

	void EndEditDeck();

	void RecordQuicklyBuildClick(int quicklyBuildId);

	void ReportDeckCreate(DeckInfo deckInfo);

	void ReportDeckCover(DeckInfo deckInfo);
}
