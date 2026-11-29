using System;
using System.Collections.Generic;

public class SelectableComponentData
{
	public ISelectedData? FirstOpenOperationData;

	public Action? OtherFunction;

	public Action<object>? OnPropItemFunction;

	public Action<List<ISelectedData>, SelectableExpData>? OnChangeSelectedFunction;

	public Func<List<ISelectedData>, int, int, int, bool>? CheckIfCanAddFunction;

	public bool IsSingleSelected { get; set; }

	public bool IsNumSelectable { get; set; } = true;

	public int MaxSelectedGridNum { get; set; } = 20;

	public bool OnlyGold { get; set; }

	public bool IsSelectFrameFollowClick { get; set; }

	public bool SuitActive { get; set; }

	public bool IsNeedSort { get; set; } = true;
}
