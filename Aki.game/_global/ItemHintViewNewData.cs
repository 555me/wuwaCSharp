using System;
using CSharpScript.Game.Ui;

public class ItemHintViewNewData : UiViewData
{
	public string? TitleTextId;

	public Func<bool>? CheckNext;

	public Func<ItemRewardInfo>? ShiftItem;

	public int? MaxShowCount;

	public int? AddItemTime;

	public int? ItemSliderTime;

	public int? ItemShowTime;

	public string? SlotResourceId;

	public Func<bool>? CheckPriorNext;

	public Func<ItemRewardInfo>? ShiftPriorItem;

	public int? PriorMaxShowCount;

	public int? AddPriorItemTime;

	public int? PriorItemSliderTime;

	public int? PriorItemShowTime;

	public string? PriorSlotResourceId;
}
