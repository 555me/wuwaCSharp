using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

namespace CSharpScript.Game.Module.PhantomArena.Prepare;

public interface IPhantomArenaDeckOverviewTabViewModel : IPhantomArenaTabViewModelBase
{
	int UsedDeckIndex { get; set; }

	int SelectedDeckIndex { get; set; }

	DeckInfo? RecommendDeck { get; set; }

	List<DeckInfo> EditableDeckList { get; set; }

	bool CanShowSelectBtnInDeckOverviewTabView { get; set; }

	bool DeckSelectedConfirmFlag { get; set; }

	Action<bool> HideRoleTexture { get; set; }

	Action<string> SetViewTitle { get; set; }

	Action<string> SetViewIcon { get; set; }

	Action<int> SetViewHelpId { get; set; }

	Action<bool> SetViewHelpBtnActive { get; set; }

	DeckInfo CreateEmptyTempDeck();

	DeckInfo CreateTempDeckFromDeck(DeckInfo srcDeck);

	void StartEditDeck(DeckInfo deck);

	void UpdateEditableDeckList();

	void ReportDeckCreate(DeckInfo deckInfo);

	void ReportDeckCover(DeckInfo deckInfo);

	void ReportDeckDelete(DeckInfo deckInfo);

	void SetOverrideCloseFunc(Action func);

	void ResetOverrideCloseFunc();
}
