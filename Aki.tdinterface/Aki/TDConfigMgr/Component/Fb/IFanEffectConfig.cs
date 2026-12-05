using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFanEffectConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFanEffectConfig Instance;

	public virtual string EffectPath => Instance.EffectPath;

	public virtual float DefaultEffectLength => Instance.DefaultEffectLength;

	public virtual string? HitEffectPath => Instance.HitEffectPath;

	public static IFanEffectConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IFanEffectConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFanEffectConfig
		{
			Instance = instance.Value
		};
	}
}
