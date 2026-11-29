namespace CSharpScript.Game.Module.UiNavigation;

public class GamepadMoveRightComponent : GamepadInteractComponentBase
{
	public GamepadMoveRightComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		UiNavigationNewController.Instance.GamepadControlMouseMoveRight(value);
	}
}
