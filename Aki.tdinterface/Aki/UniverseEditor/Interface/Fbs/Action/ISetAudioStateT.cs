namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetAudioStateT
{
	public IAudioStateT AudioConfig { get; set; }

	public ISetAudioStateT()
	{
		AudioConfig = null;
	}
}
