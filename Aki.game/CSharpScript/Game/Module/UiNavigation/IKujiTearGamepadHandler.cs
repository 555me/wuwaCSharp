namespace CSharpScript.Game.Module.UiNavigation;

public interface IKujiTearGamepadHandler
{
	bool GetGamepadCanPress();

	void OnGamepadPress();

	void OnGamepadRelease();

	void OnGamepadHold(float percent);
}
