using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStreamingRtEffectRef
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStreamingRtEffectRef Instance;

	public virtual string ActorRefKey => Instance.ActorRefKey;

	public static IStreamingRtEffectRef Create(Aki.UniverseEditor.Interface.Fbs.Component.IStreamingRtEffectRef? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStreamingRtEffectRef
		{
			Instance = instance.Value
		};
	}
}
