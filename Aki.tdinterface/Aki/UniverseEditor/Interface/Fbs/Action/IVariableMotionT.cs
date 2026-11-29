namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVariableMotionT
{
	public EMoveMotion Type { get; set; }

	public float Acceleration { get; set; }

	public float MaxSpeed { get; set; }

	public IVariableMotionT()
	{
		Type = EMoveMotion.UniformMotion;
		Acceleration = 0f;
		MaxSpeed = 0f;
	}
}
