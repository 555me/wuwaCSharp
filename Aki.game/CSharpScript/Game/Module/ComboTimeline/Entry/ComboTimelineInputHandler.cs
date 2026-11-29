using System;
using CSharpScript.Game.Input;

namespace CSharpScript.Game.Module.ComboTimeline.Entry;

public class ComboTimelineInputHandler : IInputHandler
{
	private readonly InputFilter Filter = new InputFilter(ComboTimelineDefine.recordedInputActions, null, null, null);

	private readonly Action<EInputAction> OnPress;

	private readonly Action<EInputAction> OnRelease;

	public ComboTimelineInputHandler(Action<EInputAction> onPress, Action<EInputAction> onRelease)
	{
		OnPress = onPress;
		OnRelease = onRelease;
	}

	public int GetPriority()
	{
		return 100000;
	}

	public InputFilter GetInputFilter()
	{
		return Filter;
	}

	public void HandlePressEvent(EInputAction action, float time)
	{
		OnPress(action);
	}

	public void HandleReleaseEvent(EInputAction action, float time)
	{
		OnRelease(action);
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
