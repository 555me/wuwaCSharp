using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ISpotlightTriggerShapeT
{
	public ETriggerShape Type { get; set; }

	public IVectorInfoT Center { get; set; }

	public int HalfAngle { get; set; }

	public int Height { get; set; }

	public int Yaw { get; set; }

	public int Pitch { get; set; }

	public byte NullMask { get; set; }

	public ISpotlightTriggerShapeT()
	{
		Type = ETriggerShape.Box;
		Center = null;
		HalfAngle = 0;
		Height = 0;
		Yaw = 0;
		Pitch = 0;
		NullMask = 0;
	}
}
