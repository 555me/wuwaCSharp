namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRoleSceneVoiceT
{
	public EAudioType Type { get; set; }

	public int VoiceGroupData { get; set; }

	public IRoleSceneVoiceT()
	{
		Type = EAudioType.RoleSceneVoice;
		VoiceGroupData = 0;
	}
}
