using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IIntervalSplineSpawnAllActorAudioT
{
	public EIntervalSplineSpawnAudioConfigType Type { get; set; }

	public string AkEvent { get; set; }

	public IVectorInfoT Offset { get; set; }

	public IIntervalSplineSpawnAllActorAudioT()
	{
		Type = EIntervalSplineSpawnAudioConfigType.AllActorAddAudio;
		AkEvent = null;
		Offset = null;
	}
}
