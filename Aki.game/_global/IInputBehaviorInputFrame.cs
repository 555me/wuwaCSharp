using System.Collections.Generic;
using CSharpScript.Game.Input;

public class IInputBehaviorInputFrame
{
	public HashSet<EInputAction> PressedActions { get; init; } = new HashSet<EInputAction>();

	public List<IInputBehaviorReleaseEvent> ReleaseEvents { get; init; } = new List<IInputBehaviorReleaseEvent>();

	public List<IInputBehaviorHoldState> HoldStates { get; init; } = new List<IInputBehaviorHoldState>();
}
