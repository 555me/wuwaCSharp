using System;

public class VisionRefineTabCostItemData
{
	public bool IsChosen;

	public EVisionRefineCostType CostType;

	public string? TabTextId;

	public Action? OnClick;

	public Func<EVisionRefineCostType, bool>? CanChangeExecute;
}
