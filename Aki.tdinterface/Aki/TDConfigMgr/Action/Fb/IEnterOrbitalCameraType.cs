using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnterOrbitalCameraType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnterOrbitalCameraType Instance;

	public virtual EEnterOrbitalCameraType Type => (EEnterOrbitalCameraType)Instance.Type;

	public static IEnterOrbitalCameraType Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnterOrbitalCameraType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnterOrbitalCameraType
		{
			Instance = instance.Value
		};
	}
}
