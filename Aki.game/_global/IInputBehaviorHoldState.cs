using CSharpScript.Game.Input;

public class IInputBehaviorHoldState
{
	public EInputAction Action { get; init; }

	public double HoldDuration { get; init; }

	public bool PressedInNotify { get; init; }

	public int PressId { get; init; }
}
