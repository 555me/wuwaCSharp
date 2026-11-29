using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFocusObjectRotationConfigT
{
	public IVectorInfoT TargetRotation { get; set; }

	public string SpeedCurve { get; set; }

	public IFocusObjectRotationConfigT()
	{
		TargetRotation = null;
		SpeedCurve = null;
	}
}
