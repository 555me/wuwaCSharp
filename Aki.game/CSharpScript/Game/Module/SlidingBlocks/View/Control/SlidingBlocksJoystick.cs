using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;

namespace CSharpScript.Game.Module.SlidingBlocks.View.Control;

public class SlidingBlocksJoystick : Joystick
{
	public override void SetVisible(EBattleUiVisibleReason visibleReason, bool bVisible)
	{
		JoystickVisible = bVisible;
	}

	protected override void UpdateJoystickVisible()
	{
	}
}
