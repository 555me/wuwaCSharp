using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRemoveEffectBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRemoveEffectBase Instance;

	public virtual EEffectType Type => (EEffectType)Instance.Type;

	public virtual string Path => Instance.Path;

	public static IRemoveEffectBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IRemoveEffectBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRemoveEffectBase
		{
			Instance = instance.Value
		};
	}
}
