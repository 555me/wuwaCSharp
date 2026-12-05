using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAudioControlType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAudioControlType Instance;

	public virtual EAudioControlType Type => (EAudioControlType)Instance.Type;

	public static IAudioControlType Create(Aki.UniverseEditor.Interface.Fbs.Component.IAudioControlType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAudioControlType
		{
			Instance = instance.Value
		};
	}
}
