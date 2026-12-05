using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGraph3dEffectBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGraph3dEffectBase Instance;

	public virtual EGraph3dEffectType Type => (EGraph3dEffectType)Instance.Type;

	public static IGraph3dEffectBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IGraph3dEffectBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGraph3dEffectBase
		{
			Instance = instance.Value
		};
	}
}
