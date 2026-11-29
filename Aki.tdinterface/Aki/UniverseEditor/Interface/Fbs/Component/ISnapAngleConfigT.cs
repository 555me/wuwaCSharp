namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISnapAngleConfigT
{
	public float Angle { get; set; }

	public float Range { get; set; }

	public ISnapAngleConfigT()
	{
		Angle = 0f;
		Range = 0f;
	}
}
