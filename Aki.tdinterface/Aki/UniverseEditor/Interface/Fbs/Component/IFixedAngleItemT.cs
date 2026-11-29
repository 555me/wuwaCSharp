namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFixedAngleItemT
{
	public int InitAngle { get; set; }

	public int TargetAngle { get; set; }

	public int RotateAngle { get; set; }

	public IFixedAngleItemT()
	{
		InitAngle = 0;
		TargetAngle = 0;
		RotateAngle = 0;
	}
}
