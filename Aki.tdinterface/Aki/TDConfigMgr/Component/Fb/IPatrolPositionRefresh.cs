using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPatrolPositionRefresh
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPatrolPositionRefresh Instance;

	public virtual EPatrolPositionRefreshType Type => (EPatrolPositionRefreshType)Instance.Type;

	public static IPatrolPositionRefresh Create(Aki.UniverseEditor.Interface.Fbs.Component.IPatrolPositionRefresh? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPatrolPositionRefresh
		{
			Instance = instance.Value
		};
	}
}
