using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBlendAnimTargetBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBlendAnimTargetBase Instance;

	public virtual EBlendAnimTarget Type => (EBlendAnimTarget)Instance.Type;

	public static IBlendAnimTargetBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IBlendAnimTargetBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBlendAnimTargetBase
		{
			Instance = instance.Value
		};
	}
}
