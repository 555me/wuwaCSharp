using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityGroupFailureCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityGroupFailureCondition Instance;

	public virtual EEntityGroupFailureCondition Type => (EEntityGroupFailureCondition)Instance.Type;

	public static IEntityGroupFailureCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityGroupFailureCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityGroupFailureCondition
		{
			Instance = instance.Value
		};
	}
}
