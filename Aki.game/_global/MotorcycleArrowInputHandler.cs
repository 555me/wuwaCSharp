using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Game.Input;

public class MotorcycleArrowInputHandler : IInputHandler
{
	private const int MOTORARROW_PRIORITY = 100;

	protected InputFilter? InputGroup;

	protected readonly Dictionary<EInputAxis, float> AxisValues = new Dictionary<EInputAxis, float>();

	private readonly List<InputEvent> InputEvents = new List<InputEvent>();

	private int InputEventIdCounter;

	public void Init()
	{
		InputGroup = new InputFilter(InputFilterManager.CharacterActions, null, InputFilterManager.CharacterAxes, null);
	}

	public int GetPriority()
	{
		return 100;
	}

	public InputFilter GetInputFilter()
	{
		if (InputGroup == null)
		{
			Init();
		}
		return InputGroup;
	}

	public void HandlePressEvent(CSharpScript.Game.Input.EInputAction action, float time)
	{
		BattleInputModel instance = BattleInputModel.Instance;
		if (instance != null && instance.GetInputEnable(action))
		{
			InputEvent inputEvent = new InputEvent(action, EInputState.Press, time);
			inputEvent.Id = InputEventIdCounter++;
			InputEvents.Add(inputEvent);
		}
	}

	public void HandleReleaseEvent(CSharpScript.Game.Input.EInputAction action, float time)
	{
	}

	public void HandleHoldEvent(CSharpScript.Game.Input.EInputAction action, float time)
	{
	}

	public void HandleInputAxis(EInputAxis axis, float value)
	{
		if (axis == EInputAxis.MoveRight)
		{
			AxisValues[axis] = value;
		}
	}

	public void ClearInputAxis(bool nextFrame)
	{
		AxisValues.Clear();
	}

	public void ClearSingleAxisInput(EInputAxis axis, bool nextFrame)
	{
		if (AxisValues.ContainsKey(axis))
		{
			AxisValues.Remove(axis);
		}
	}

	public void PreProcessInput(float deltaTime, bool gamePaused)
	{
	}

	public void PostProcessInput(float deltaTime, bool gamePaused)
	{
		MotorcycleArrowSubController controller = GetController();
		if (controller == null)
		{
			return;
		}
		float rightInput = (AxisValues.TryGetValue(EInputAxis.MoveRight, out var value) ? value : 0f);
		controller.MoveRight(rightInput, deltaTime);
		foreach (InputEvent inputEvent in InputEvents)
		{
			if (inputEvent.Action == CSharpScript.Game.Input.EInputAction.跳跃)
			{
				controller.ExecSkillAction();
			}
		}
		InputEvents.Clear();
	}

	public MotorcycleArrowSubController? GetController()
	{
		KscSubControllerBase curSubController = KuroSimpleCombatController.Instance.CurSubController;
		if (curSubController == null)
		{
			return null;
		}
		return curSubController as MotorcycleArrowSubController;
	}
}
