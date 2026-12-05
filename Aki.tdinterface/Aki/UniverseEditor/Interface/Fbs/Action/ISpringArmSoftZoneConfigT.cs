namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISpringArmSoftZoneConfigT
{
	public ISingleAxisSpringArmSoftZoneConfigT LeftRightConfig { get; set; }

	public ISingleAxisSpringArmSoftZoneConfigT ForwardBackConfig { get; set; }

	public ISingleAxisSpringArmSoftZoneConfigT UpDownConfig { get; set; }

	public ISpringArmSoftZoneConfigT()
	{
		LeftRightConfig = null;
		ForwardBackConfig = null;
		UpDownConfig = null;
	}
}
