namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFreeAngleItemT
{
	public int InitAngle { get; set; }

	public int TargetAngle { get; set; }

	public IFreeAngleItemT()
	{
		InitAngle = 0;
		TargetAngle = 0;
	}
}
