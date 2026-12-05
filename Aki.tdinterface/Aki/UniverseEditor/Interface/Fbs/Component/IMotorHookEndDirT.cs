using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMotorHookEndDirT
{
	public IVectorInfoT EndRot { get; set; }

	public string TransitionCurve { get; set; }

	public IMotorHookEndDirT()
	{
		EndRot = null;
		TransitionCurve = null;
	}
}
