using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBlendAnimTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBlendAnimTypeBase Instance;

	public virtual EBlendAnimType Type => (EBlendAnimType)Instance.Type;

	public static IBlendAnimTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IBlendAnimTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBlendAnimTypeBase
		{
			Instance = instance.Value
		};
	}
}
