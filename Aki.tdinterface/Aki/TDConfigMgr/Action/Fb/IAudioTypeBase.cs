using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAudioTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAudioTypeBase Instance;

	public virtual EAudioType Type => (EAudioType)Instance.Type;

	public static IAudioTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IAudioTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAudioTypeBase
		{
			Instance = instance.Value
		};
	}
}
