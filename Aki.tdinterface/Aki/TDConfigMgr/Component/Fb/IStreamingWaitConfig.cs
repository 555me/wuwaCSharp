using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStreamingWaitConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStreamingWaitConfig Instance;

	public virtual float MinWaitStreamDuration => Instance.MinWaitStreamDuration;

	public virtual float MaxWaitStreamDuration => Instance.MaxWaitStreamDuration;

	public static IStreamingWaitConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IStreamingWaitConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStreamingWaitConfig
		{
			Instance = instance.Value
		};
	}
}
