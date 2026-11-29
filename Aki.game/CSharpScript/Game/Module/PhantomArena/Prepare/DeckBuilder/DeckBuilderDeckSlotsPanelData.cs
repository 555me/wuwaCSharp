using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderDeckSlotsPanelData : IDeckBuilderDeckSlotsPanelData
{
	public DeckInfo DeckInfo { get; set; }

	public float? SlotLongPressStartTime { get; set; }

	public float? SlotLongPressEndTime { get; set; }

	public Action<DeckBuilderCardSlotItem>? OnCoreSlotItemSortClick { get; set; }

	public Action<DeckBuilderCardSlotItem, float>? OnCoreSlotItemLongPress { get; set; }

	public Action? OnSlotItemLongPressEnd { get; set; }

	public Action<DeckBuilderCardSlotItem, EToggleState>? OnCoreSlotItemToggleStateChange { get; set; }

	public Func<DeckBuilderCardSlotItem, bool> CanCoreSlotItemToggleChange { get; set; }

	public Action<DeckBuilderCardSlotItem>? OnNormalSlotItemSortClick { get; set; }

	public Action<DeckBuilderCardSlotItem, float>? OnNormalSlotItemLongPress { get; set; }

	public Action<DeckBuilderCardSlotItem, EToggleState>? OnNormalSlotItemToggleStateChange { get; set; }

	public Func<DeckBuilderCardSlotItem, bool> CanNormalSlotItemToggleChange { get; set; }

	public Action<DeckBuilderCardSlotItem, EToggleState>? OnFieldSlotItemToggleStateChange { get; set; }

	public Func<DeckBuilderCardSlotItem, bool> CanFieldSlotItemToggleChange { get; set; }

	public Action<DeckBuilderCardSlotItem>? OnFieldCardItemEffectBtnClick { get; set; }

	public Action<int>? OnSlotCardPointEnterCallback { get; set; }

	public Action? OnSlotCardPointExitCallback { get; set; }

	public CardSlotSortContext SortContext { get; set; }

	public bool ShowLocked { get; set; }

	public bool ShowOutlook { get; set; }

	public bool IsNeedFieldCard { get; set; }

	public bool IsNeedRequestCheckCardSkillUnlock { get; set; }
}
