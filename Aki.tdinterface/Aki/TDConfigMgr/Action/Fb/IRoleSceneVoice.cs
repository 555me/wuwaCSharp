using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRoleSceneVoice : IAudioTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRoleSceneVoice Instance;

	public override EAudioType Type => (EAudioType)Instance.Type;

	public virtual int VoiceGroupData => Instance.VoiceGroupData;

	public static IRoleSceneVoice Create(Aki.UniverseEditor.Interface.Fbs.Action.IRoleSceneVoice? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleSceneVoice
		{
			Instance = instance.Value
		};
	}
}
