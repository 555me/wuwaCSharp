using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnterOrbitalCameraControlBySpline : IEnterOrbitalCameraType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnterOrbitalCameraControlBySpline Instance;

	public override EEnterOrbitalCameraType Type => (EEnterOrbitalCameraType)Instance.Type;

	public virtual int StartSpline => Instance.StartSpline;

	public static IEnterOrbitalCameraControlBySpline Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnterOrbitalCameraControlBySpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnterOrbitalCameraControlBySpline
		{
			Instance = instance.Value
		};
	}
}
