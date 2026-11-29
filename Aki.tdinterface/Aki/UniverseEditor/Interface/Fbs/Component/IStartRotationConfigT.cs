using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStartRotationConfigT
{
	public IVectorInfoT TargetRotation { get; set; }

	public float AngularSpeed { get; set; }

	public IStartRotationConfigT()
	{
		TargetRotation = null;
		AngularSpeed = 0f;
	}
}
