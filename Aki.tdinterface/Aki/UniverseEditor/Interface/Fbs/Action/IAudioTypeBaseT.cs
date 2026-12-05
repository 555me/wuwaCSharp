namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAudioTypeBaseT
{
	public EAudioType Type { get; set; }

	public IAudioTypeBaseT()
	{
		Type = EAudioType.RoleSceneVoice;
	}
}
