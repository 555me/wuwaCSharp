using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IEntityDistanceLimitingCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IEntityDistanceLimitingCondition Instance;

	public virtual int EntityId => Instance.EntityId;

	public virtual float MaxDistance => Instance.MaxDistance;

	public virtual float OverMaxCountdown => Instance.OverMaxCountdown;

	public static IEntityDistanceLimitingCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.IEntityDistanceLimitingCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityDistanceLimitingCondition
		{
			Instance = instance.Value
		};
	}
}
