using CSharpScript.Game.Input;

public class MotorcycleArrowBlockHandler : IInputHandler
{
	private const int MOTORARROW_BLOCK_PRIORITY = 99;

	public void Init()
	{
	}

	public int GetPriority()
	{
		return 99;
	}

	public InputFilter GetInputFilter()
	{
		return new InputFilter(null, InputFilterManager.CharacterActions, null, InputFilterManager.CharacterAxes);
	}

	public void HandlePressEvent(EInputAction action, float time)
	{
	}

	public void HandleReleaseEvent(EInputAction action, float time)
	{
	}

	public void HandleHoldEvent(EInputAction action, float time)
	{
	}

	public void HandleInputAxis(EInputAxis axis, float value)
	{
	}

	public void ClearInputAxis(bool nextFrame)
	{
	}

	public void ClearSingleAxisInput(EInputAxis axis, bool nextFrame)
	{
	}

	public void PreProcessInput(float deltaTime, bool gamePaused)
	{
	}

	public void PostProcessInput(float deltaTime, bool gamePaused)
	{
	}
}
