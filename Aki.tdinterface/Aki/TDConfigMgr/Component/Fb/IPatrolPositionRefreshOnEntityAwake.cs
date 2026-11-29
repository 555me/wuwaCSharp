using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPatrolPositionRefreshOnEntityAwake : IPatrolPositionRefreshTrigger
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPatrolPositionRefreshOnEntityAwake Instance;

	public override EPatrolPositionRefreshTriggerType Type => (EPatrolPositionRefreshTriggerType)Instance.Type;

	public static IPatrolPositionRefreshOnEntityAwake Create(Aki.UniverseEditor.Interface.Fbs.Component.IPatrolPositionRefreshOnEntityAwake? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPatrolPositionRefreshOnEntityAwake
		{
			Instance = instance.Value
		};
	}
}
