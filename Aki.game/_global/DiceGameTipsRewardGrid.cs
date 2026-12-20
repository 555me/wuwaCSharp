using System;

internal sealed class DiceGameTipsRewardGrid : DiceGameRewardGrid
{
	internal Action<int>? Clicked;

	internal Func<int, string>? RightTopTextCallBack;

	protected override void OnRefresh(TItem data, bool isSelected, int gridIndex)
	{
		RefreshItem(data, RightTopTextCallBack?.Invoke(gridIndex));
	}

	protected override void OnExtendToggleClicked()
	{
		Clicked?.Invoke(GridIndex);
	}
}
