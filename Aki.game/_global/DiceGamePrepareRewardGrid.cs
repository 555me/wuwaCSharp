using System;

internal sealed class DiceGamePrepareRewardGrid : CommonItemSmallItemGrid
{
	internal Action? Clicked;

	protected override void OnExtendToggleClicked()
	{
		Clicked?.Invoke();
	}
}
