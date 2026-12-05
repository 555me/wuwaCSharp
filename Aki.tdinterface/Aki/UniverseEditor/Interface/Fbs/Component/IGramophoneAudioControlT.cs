namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGramophoneAudioControlT
{
	public EAudioControlType Type { get; set; }

	public IGramophoneAudioControlT()
	{
		Type = EAudioControlType.Gramophone;
	}
}
