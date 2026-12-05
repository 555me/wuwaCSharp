using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;

public class PhotoJoystickPanel : Joystick
{
	public override void SetVisible(EBattleUiVisibleReason visibleReason, bool bVisible)
	{
		JoystickVisible = bVisible;
	}

	protected override void UpdateJoystickVisible()
	{
	}
}
