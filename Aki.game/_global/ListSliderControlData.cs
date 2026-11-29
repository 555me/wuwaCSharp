using System;
using UnrealEngine;

public class ListSliderControlData<T> : IListSliderControlData<T> where T : SliderItem
{
	public UUIItem ParentUi { get; set; }

	public Func<T> CreateProxyFunction { get; set; }

	public Func<bool> CheckNext { get; set; }

	public UUIItem? ChildTemplate { get; set; }

	public string? ChildResourceId { get; set; }

	public int? MaxShowCount { get; set; }

	public float? AddItemTime { get; set; }

	public float? ItemSliderTime { get; set; }

	public float? ItemShowTime { get; set; }

	public ESliderMode? SliderMode { get; set; }

	public ETickItemMode? TickMode { get; set; }

	public Action? FinishCallback { get; set; }

	public ListSliderControlData(UUIItem parentUi, Func<T> createProxyFunction, Func<bool> checkNext)
	{
		ParentUi = parentUi;
		CreateProxyFunction = createProxyFunction;
		CheckNext = checkNext;
	}
}
