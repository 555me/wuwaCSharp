using System.Collections.Generic;

internal class InputBehaviorAnsState
{
	public bool Executing;

	public bool Executed;

	public IInputBehaviorParam Param { get; }

	public InputBehaviorInputHandler InputHandler { get; }

	public List<InputBehaviorRuntimeState> Behaviors { get; }

	public float TotalDuration { get; }

	public InputBehaviorAnsState(IInputBehaviorParam param, InputBehaviorInputHandler inputHandler, List<InputBehaviorRuntimeState> behaviors, float totalDuration)
	{
		Param = param;
		InputHandler = inputHandler;
		Behaviors = behaviors;
		TotalDuration = totalDuration;
	}
}
