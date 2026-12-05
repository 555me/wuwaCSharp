using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAudioRangeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAudioRangeConfig Instance;

	public virtual string LeaveAkEvent => Instance.LeaveAkEvent;

	public static IAudioRangeConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IAudioRangeConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAudioRangeConfig
		{
			Instance = instance.Value
		};
	}
}
