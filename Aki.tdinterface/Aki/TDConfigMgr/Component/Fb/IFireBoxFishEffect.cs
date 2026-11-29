using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFireBoxFishEffect : IGraph3dEffectBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFireBoxFishEffect Instance;

	public override EGraph3dEffectType Type => (EGraph3dEffectType)Instance.Type;

	public virtual string Effect => Instance.Effect;

	public static IFireBoxFishEffect Create(Aki.UniverseEditor.Interface.Fbs.Component.IFireBoxFishEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFireBoxFishEffect
		{
			Instance = instance.Value
		};
	}
}
