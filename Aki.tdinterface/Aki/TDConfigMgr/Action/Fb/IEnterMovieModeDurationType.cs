using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnterMovieModeDurationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnterMovieModeDurationType Instance;

	public virtual EEnterMovieModeDurationType Type => (EEnterMovieModeDurationType)Instance.Type;

	public static IEnterMovieModeDurationType Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnterMovieModeDurationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnterMovieModeDurationType
		{
			Instance = instance.Value
		};
	}
}
