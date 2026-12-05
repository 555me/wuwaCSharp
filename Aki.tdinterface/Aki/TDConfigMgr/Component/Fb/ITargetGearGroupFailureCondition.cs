using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITargetGearGroupFailureCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITargetGearGroupFailureCondition Instance;

	public virtual ETargetGearGroupFailureCondition Type => (ETargetGearGroupFailureCondition)Instance.Type;

	public static ITargetGearGroupFailureCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.ITargetGearGroupFailureCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITargetGearGroupFailureCondition
		{
			Instance = instance.Value
		};
	}
}
