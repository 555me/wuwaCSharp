using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class InputBehaviorConditionContext
{
	public bool[] Results { get; }

	public int[] HoldTriggeredPressIds { get; }

	public List<IPendingHoldConsumption> PendingHoldConsumptions { get; } = new List<IPendingHoldConsumption>();

	public SInputBehavior Behavior { get; }

	public ConditionArray? FormulaSolver { get; }

	public InputBehaviorConditionContext(SInputBehavior behavior, bool[] results, ConditionArray? formulaSolver)
	{
		Behavior = behavior;
		Results = results;
		FormulaSolver = formulaSolver;
		HoldTriggeredPressIds = new int[Results.Length];
	}
}
