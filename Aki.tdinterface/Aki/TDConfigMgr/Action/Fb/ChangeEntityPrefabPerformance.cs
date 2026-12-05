using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeEntityPrefabPerformance : ActionParams
{
	private IChangeEntityPrefabPerformance Instance;

	public virtual EChangeEntityPrefabPerformanceType Type => (EChangeEntityPrefabPerformanceType)Instance.Type;

	public static ChangeEntityPrefabPerformance Create(IChangeEntityPrefabPerformance? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeEntityPrefabPerformance
		{
			Instance = instance.Value
		};
	}
}
