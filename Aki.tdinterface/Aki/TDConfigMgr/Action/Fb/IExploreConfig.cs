using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IExploreConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IExploreConfig Instance;

	public virtual EExploreStateType Type => (EExploreStateType)Instance.Type;

	public static IExploreConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IExploreConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExploreConfig
		{
			Instance = instance.Value
		};
	}
}
