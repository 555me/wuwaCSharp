using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPatrolPositionRefreshOnEntityVisibilityShown : IPatrolPositionRefreshTrigger
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPatrolPositionRefreshOnEntityVisibilityShown Instance;

	public override EPatrolPositionRefreshTriggerType Type => (EPatrolPositionRefreshTriggerType)Instance.Type;

	public static IPatrolPositionRefreshOnEntityVisibilityShown Create(Aki.UniverseEditor.Interface.Fbs.Component.IPatrolPositionRefreshOnEntityVisibilityShown? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPatrolPositionRefreshOnEntityVisibilityShown
		{
			Instance = instance.Value
		};
	}
}
