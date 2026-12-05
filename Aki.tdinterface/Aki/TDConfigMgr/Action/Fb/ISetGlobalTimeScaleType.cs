using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetGlobalTimeScaleType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetGlobalTimeScaleType Instance;

	public virtual ESetTimeScaleType Type => (ESetTimeScaleType)Instance.Type;

	public static ISetGlobalTimeScaleType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetGlobalTimeScaleType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetGlobalTimeScaleType
		{
			Instance = instance.Value
		};
	}
}
