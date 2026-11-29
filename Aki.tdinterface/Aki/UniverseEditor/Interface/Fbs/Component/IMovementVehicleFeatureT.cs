namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMovementVehicleFeatureT
{
	public EVehicleFeatureFlag Type { get; set; }

	public int MoveSpline { get; set; }

	public IMovementPerformConfigT MovePerformConfig { get; set; }

	public byte NullMask { get; set; }

	public IMovementVehicleFeatureT()
	{
		Type = EVehicleFeatureFlag.None;
		MoveSpline = 0;
		MovePerformConfig = null;
		NullMask = 0;
	}
}
