using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;

public class ComboTeachingInputHandler : IInputHandler
{
	public InputFilter? InputFilter;

	public int GetPriority()
	{
		return 1;
	}

	public InputFilter GetInputFilter()
	{
		if (InputFilter == null)
		{
			InputFilter = new InputFilter(new EInputAction[6]
			{
				EInputAction.攻击,
				EInputAction.大招,
				EInputAction.跳跃,
				EInputAction.闪避,
				EInputAction.技能1,
				EInputAction.瞄准
			}, null, null, null);
		}
		return InputFilter;
	}

	public void HandlePressEvent(EInputAction action, float time)
	{
		EventSystem.Instance.Emit(EEventName.ComboTeachingPress, action, time);
	}

	public void HandleReleaseEvent(EInputAction action, float time)
	{
		EventSystem.Instance.Emit(EEventName.ComboTeachingRelease, action, time);
	}

	public void HandleHoldEvent(EInputAction action, float time)
	{
		EventSystem.Instance.Emit(EEventName.ComboTeachingHold, action, time);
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
