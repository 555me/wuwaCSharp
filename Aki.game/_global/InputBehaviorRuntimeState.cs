using AkiClient.Game.Aki.Character.BaseCharacter;

internal class InputBehaviorRuntimeState
{
	public bool ConditionSatisfied;

	public bool DispatchAttempted;

	public SInputBehavior Config { get; }

	public InputBehaviorConditionContext ConditionContext { get; }

	public InputBehaviorRuntimeState(SInputBehavior config, InputBehaviorConditionContext conditionContext)
	{
		Config = config;
		ConditionContext = conditionContext;
	}
}
