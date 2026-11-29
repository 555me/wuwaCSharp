using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IChangeSelfEntityPrefabPerformance : ChangeEntityPrefabPerformance
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IChangeSelfEntityPrefabPerformance Instance;

	public override EChangeEntityPrefabPerformanceType Type => (EChangeEntityPrefabPerformanceType)Instance.Type;

	public virtual string PerformanceTag => Instance.PerformanceTag;

	public static IChangeSelfEntityPrefabPerformance Create(Aki.UniverseEditor.Interface.Fbs.Action.IChangeSelfEntityPrefabPerformance? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChangeSelfEntityPrefabPerformance
		{
			Instance = instance.Value
		};
	}
}
