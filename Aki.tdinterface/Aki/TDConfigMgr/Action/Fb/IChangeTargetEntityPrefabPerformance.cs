using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IChangeTargetEntityPrefabPerformance : ChangeEntityPrefabPerformance
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IChangeTargetEntityPrefabPerformance Instance;

	public override EChangeEntityPrefabPerformanceType Type => (EChangeEntityPrefabPerformanceType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual string PerformanceTag => Instance.PerformanceTag;

	public static IChangeTargetEntityPrefabPerformance Create(Aki.UniverseEditor.Interface.Fbs.Action.IChangeTargetEntityPrefabPerformance? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChangeTargetEntityPrefabPerformance
		{
			Instance = instance.Value
		};
	}
}
