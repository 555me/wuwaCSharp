namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleCruisingParamsT
{
	public float ForwardSpeed { get; set; }

	public float ForwardAcceleration { get; set; }

	public bool DisableSprint { get; set; }

	public byte NullMask { get; set; }

	public IVehicleCruisingParamsT()
	{
		ForwardSpeed = 0f;
		ForwardAcceleration = 0f;
		DisableSprint = false;
		NullMask = 0;
	}
}
