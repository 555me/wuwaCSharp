using System;
using UnrealEngine;

public interface IListSliderControlData<T> where T : SliderItem
{
	UUIItem ParentUi { get; }

	Func<T> CreateProxyFunction { get; }

	Func<bool> CheckNext { get; }

	UUIItem? ChildTemplate { get; }

	string? ChildResourceId { get; }

	int? MaxShowCount { get; }

	float? AddItemTime { get; }

	float? ItemSliderTime { get; }

	float? ItemShowTime { get; }

	ESliderMode? SliderMode { get; }

	ETickItemMode? TickMode { get; }

	Action? FinishCallback { get; }
}
