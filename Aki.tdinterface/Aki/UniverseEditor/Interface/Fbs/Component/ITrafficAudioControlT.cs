namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITrafficAudioControlT
{
	public EAudioControlType Type { get; set; }

	public string EngineAudio { get; set; }

	public string BrakingAudio { get; set; }

	public string BrakingShortAudio { get; set; }

	public string HornAudio { get; set; }

	public ITrafficAudioControlT()
	{
		Type = EAudioControlType.Gramophone;
		EngineAudio = null;
		BrakingAudio = null;
		BrakingShortAudio = null;
		HornAudio = null;
	}
}
