namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetAudioEnableT
{
	public EAudioEnableType SetAudioEnableType { get; set; }

	public IRoleSceneVoiceT AudioType { get; set; }

	public ISetAudioEnableT()
	{
		SetAudioEnableType = EAudioEnableType.Enable;
		AudioType = null;
	}
}
