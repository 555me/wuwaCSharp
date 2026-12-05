namespace CSharpScript.Game.Module.VehicleStream;

public interface IMoveCheckResultAndDistance
{
	EMoveCheckResult Result { get; set; }

	float AfterAdjustDistance { get; set; }
}
