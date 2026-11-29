using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPatrolPositionRefreshTrigger
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPatrolPositionRefreshTrigger Instance;

	public virtual EPatrolPositionRefreshTriggerType Type => (EPatrolPositionRefreshTriggerType)Instance.Type;

	public static IPatrolPositionRefreshTrigger Create(Aki.UniverseEditor.Interface.Fbs.Component.IPatrolPositionRefreshTrigger? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPatrolPositionRefreshTrigger
		{
			Instance = instance.Value
		};
	}
}
