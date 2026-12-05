namespace CSharpScript.Game.Module.UiNavigation;

public class GamepadMoveForwardComponent : GamepadInteractComponentBase
{
	public GamepadMoveForwardComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		UiNavigationNewController.Instance.GamepadControlMouseMoveForward(value);
	}
}
