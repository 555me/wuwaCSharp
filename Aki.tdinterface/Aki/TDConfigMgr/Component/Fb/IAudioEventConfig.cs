using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAudioEventConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAudioEventConfig Instance;

	public virtual string? CollectAkEvent => Instance.CollectAkEvent;

	public static IAudioEventConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IAudioEventConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAudioEventConfig
		{
			Instance = instance.Value
		};
	}
}
