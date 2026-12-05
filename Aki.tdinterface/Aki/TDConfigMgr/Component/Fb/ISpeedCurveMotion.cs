using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISpeedCurveMotion
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISpeedCurveMotion Instance;

	public virtual string? SpeedCurve => Instance.SpeedCurve;

	public static ISpeedCurveMotion Create(Aki.UniverseEditor.Interface.Fbs.Component.ISpeedCurveMotion? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpeedCurveMotion
		{
			Instance = instance.Value
		};
	}
}
