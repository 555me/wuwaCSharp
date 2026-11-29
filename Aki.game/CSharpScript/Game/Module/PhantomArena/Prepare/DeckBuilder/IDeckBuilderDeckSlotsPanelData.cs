using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public interface IDeckBuilderDeckSlotsPanelData
{
	DeckInfo DeckInfo { get; set; }

	float? SlotLongPressStartTime { get; set; }

	float? SlotLongPressEndTime { get; set; }

	Action<DeckBuilderCardSlotItem>? OnCoreSlotItemSortClick { get; set; }

	Action<DeckBuilderCardSlotItem, float>? OnCoreSlotItemLongPress { get; set; }

	Action? OnSlotItemLongPressEnd { get; set; }

	Action<DeckBuilderCardSlotItem, EToggleState>? OnCoreSlotItemToggleStateChange { get; set; }

	Func<DeckBuilderCardSlotItem, bool> CanCoreSlotItemToggleChange { get; set; }

	Action<DeckBuilderCardSlotItem>? OnNormalSlotItemSortClick { get; set; }

	Action<DeckBuilderCardSlotItem, float>? OnNormalSlotItemLongPress { get; set; }

	Action<DeckBuilderCardSlotItem, EToggleState>? OnNormalSlotItemToggleStateChange { get; set; }

	Func<DeckBuilderCardSlotItem, bool> CanNormalSlotItemToggleChange { get; set; }

	Action<DeckBuilderCardSlotItem, EToggleState>? OnFieldSlotItemToggleStateChange { get; set; }

	Func<DeckBuilderCardSlotItem, bool> CanFieldSlotItemToggleChange { get; set; }

	Action<DeckBuilderCardSlotItem>? OnFieldCardItemEffectBtnClick { get; set; }

	Action<int>? OnSlotCardPointEnterCallback { get; set; }

	Action? OnSlotCardPointExitCallback { get; set; }

	CardSlotSortContext SortContext { get; set; }

	bool ShowLocked { get; set; }

	bool ShowOutlook { get; set; }

	bool IsNeedFieldCard { get; set; }

	bool IsNeedRequestCheckCardSkillUnlock { get; set; }
}
