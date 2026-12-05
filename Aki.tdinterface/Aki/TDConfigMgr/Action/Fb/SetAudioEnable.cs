using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetAudioEnable : ActionParams
{
	private ISetAudioEnable Instance;

	private IRoleSceneVoice? _AudioTypeCache;

	private bool _AudioTypeInited;

	public virtual EAudioEnableType SetAudioEnableType => (EAudioEnableType)Instance.SetAudioEnableType;

	public virtual IRoleSceneVoice AudioType
	{
		get
		{
			if (_AudioTypeInited)
			{
				return _AudioTypeCache;
			}
			_AudioTypeInited = true;
			_AudioTypeCache = IRoleSceneVoice.Create(Instance.AudioType);
			return _AudioTypeCache;
		}
	}

	public static SetAudioEnable Create(ISetAudioEnable? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetAudioEnable
		{
			Instance = instance.Value
		};
	}
}
