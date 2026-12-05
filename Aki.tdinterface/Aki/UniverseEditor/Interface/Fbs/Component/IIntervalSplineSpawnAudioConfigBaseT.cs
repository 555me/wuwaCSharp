namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IIntervalSplineSpawnAudioConfigBaseT
{
	public EIntervalSplineSpawnAudioConfigType Type { get; set; }

	public IIntervalSplineSpawnAudioConfigBaseT()
	{
		Type = EIntervalSplineSpawnAudioConfigType.AllActorAddAudio;
	}
}
