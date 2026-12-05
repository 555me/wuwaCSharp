using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorCatapultParamT
{
	public IVectorInfoT P1 { get; set; }

	public IVectorInfoT P2 { get; set; }

	public float Gravity { get; set; }

	public float Time { get; set; }

	public string MotionCurve { get; set; }

	public IVectorInfoT P2Rot { get; set; }

	public string P2RotCurve { get; set; }

	public byte NullMask { get; set; }

	public IMotorCatapultParamT()
	{
		P1 = null;
		P2 = null;
		Gravity = 0f;
		Time = 0f;
		MotionCurve = null;
		P2Rot = null;
		P2RotCurve = null;
		NullMask = 0;
	}
}
