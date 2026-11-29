namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITurntableControlTypeT
{
	public EControllerType Type { get; set; }

	public int RotationSpeed { get; set; }

	public ITurntableControlTypeT()
	{
		Type = EControllerType.FreeAngle;
		RotationSpeed = 0;
	}
}
