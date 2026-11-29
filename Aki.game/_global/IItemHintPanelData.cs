using System;
using UnrealEngine;

public interface IItemHintPanelData<T, TData> where T : ItemHintItemBase<TData>
{
	Func<TData> ShiftItem { get; set; }

	Func<bool> CheckNext { get; set; }

	Func<T> CreateProxyFunction { get; set; }

	UUIItem? ChildTemplate { get; set; }

	string? ChildResourceId { get; set; }

	string? TitleTextId { get; set; }

	int? MaxShowCount { get; set; }

	int? AddItemTime { get; set; }

	int? ItemSliderTime { get; set; }

	int? ItemShowTime { get; set; }

	ESliderMode? SliderMode { get; set; }

	ETickItemMode? TickMode { get; set; }

	Action? FinishCallback { get; set; }
}
