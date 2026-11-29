using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEffectAreaMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEffectAreaMode Instance;

	public virtual EEffectAreaType Type => (EEffectAreaType)Instance.Type;

	public static IEffectAreaMode Create(Aki.UniverseEditor.Interface.Fbs.Component.IEffectAreaMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEffectAreaMode
		{
			Instance = instance.Value
		};
	}
}
