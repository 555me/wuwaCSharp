using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITrafficAudioControl : IAudioControlType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITrafficAudioControl Instance;

	public override EAudioControlType Type => (EAudioControlType)Instance.Type;

	public virtual string EngineAudio => Instance.EngineAudio;

	public virtual string BrakingAudio => Instance.BrakingAudio;

	public virtual string BrakingShortAudio => Instance.BrakingShortAudio;

	public virtual string HornAudio => Instance.HornAudio;

	public static ITrafficAudioControl Create(Aki.UniverseEditor.Interface.Fbs.Component.ITrafficAudioControl? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrafficAudioControl
		{
			Instance = instance.Value
		};
	}
}
