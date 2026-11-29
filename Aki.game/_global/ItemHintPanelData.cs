using System;
using UnrealEngine;

public class ItemHintPanelData<T, TData> : IItemHintPanelData<T, TData> where T : ItemHintItemBase<TData>
{
	public Func<TData> ShiftItem { get; set; }

	public Func<bool> CheckNext { get; set; }

	public Func<T> CreateProxyFunction { get; set; }

	public UUIItem? ChildTemplate { get; set; }

	public string? ChildResourceId { get; set; }

	public string? TitleTextId { get; set; }

	public int? MaxShowCount { get; set; }

	public int? AddItemTime { get; set; }

	public int? ItemSliderTime { get; set; }

	public int? ItemShowTime { get; set; }

	public ESliderMode? SliderMode { get; set; }

	public ETickItemMode? TickMode { get; set; }

	public Action? FinishCallback { get; set; }
}
