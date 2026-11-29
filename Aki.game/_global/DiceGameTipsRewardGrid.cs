using System;

internal sealed class DiceGameTipsRewardGrid : DiceGameRewardGrid
{
	internal Action<int>? Clicked;

	internal Func<int, string>? RightTopTextCallBack;

	protected override void OnRefresh(TItem data, bool isSelected, int gridIndex)
	{
		base.OnRefresh(data, isSelected, gridIndex);
		SetRightTopValueInfo(RightTopTextCallBack?.Invoke(gridIndex) ?? string.Empty);
	}

	protected override void OnExtendToggleClicked()
	{
		Clicked?.Invoke(GridIndex);
	}
}
