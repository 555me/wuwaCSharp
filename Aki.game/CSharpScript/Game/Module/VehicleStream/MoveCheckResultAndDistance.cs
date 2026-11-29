namespace CSharpScript.Game.Module.VehicleStream;

public class MoveCheckResultAndDistance : IMoveCheckResultAndDistance
{
	public required EMoveCheckResult Result { get; set; }

	public required float AfterAdjustDistance { get; set; }
}
