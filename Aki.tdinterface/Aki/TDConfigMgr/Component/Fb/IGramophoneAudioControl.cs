using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGramophoneAudioControl : IAudioControlType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGramophoneAudioControl Instance;

	public override EAudioControlType Type => (EAudioControlType)Instance.Type;

	public static IGramophoneAudioControl Create(Aki.UniverseEditor.Interface.Fbs.Component.IGramophoneAudioControl? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGramophoneAudioControl
		{
			Instance = instance.Value
		};
	}
}
