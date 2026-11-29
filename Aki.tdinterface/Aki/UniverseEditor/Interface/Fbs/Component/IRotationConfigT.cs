using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRotationConfigT
{
	public ERotationType Type { get; set; }

	public float Time { get; set; }

	public float Cd { get; set; }

	public string Curve { get; set; }

	public IVectorInfoT Axis { get; set; }

	public float Angle { get; set; }

	public byte NullMask { get; set; }

	public IRotationConfigT()
	{
		Type = ERotationType.Relative;
		Time = 0f;
		Cd = 0f;
		Curve = null;
		Axis = null;
		Angle = 0f;
		NullMask = 0;
	}
}
