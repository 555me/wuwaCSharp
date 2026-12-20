using System;

internal sealed class DiceGamePrepareRewardGrid : DiceGameRewardGrid
{
	internal Action? Clicked;

	protected override void OnExtendToggleClicked()
	{
		Clicked?.Invoke();
	}
}
