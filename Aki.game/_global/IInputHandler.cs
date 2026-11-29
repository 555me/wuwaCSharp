using CSharpScript.Game.Input;

public interface IInputHandler
{
	int GetPriority();

	InputFilter GetInputFilter();

	void HandlePressEvent(EInputAction action, float time);

	void HandleReleaseEvent(EInputAction action, float time);

	void HandleHoldEvent(EInputAction action, float time);

	void HandleInputAxis(EInputAxis axis, float value);

	void ClearInputAxis(bool nextFrame);

	void ClearSingleAxisInput(EInputAxis axis, bool nextFrame);

	void PreProcessInput(float deltaTime, bool gamePaused);

	void PostProcessInput(float deltaTime, bool gamePaused);
}
