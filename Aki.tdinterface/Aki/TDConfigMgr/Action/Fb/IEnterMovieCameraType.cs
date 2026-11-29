using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnterMovieCameraType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnterMovieCameraType Instance;

	public virtual EMovieCameraType Type => (EMovieCameraType)Instance.Type;

	public static IEnterMovieCameraType Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnterMovieCameraType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnterMovieCameraType
		{
			Instance = instance.Value
		};
	}
}
