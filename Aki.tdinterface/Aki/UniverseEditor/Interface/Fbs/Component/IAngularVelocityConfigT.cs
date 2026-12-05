namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAngularVelocityConfigT
{
	public IRangedRandomT X { get; set; }

	public IRangedRandomT Y { get; set; }

	public IRangedRandomT Z { get; set; }

	public IAngularVelocityConfigT()
	{
		X = null;
		Y = null;
		Z = null;
	}
}
