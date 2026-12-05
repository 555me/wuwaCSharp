using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetAudioState : ActionParams
{
	private ISetAudioState Instance;

	private IAudioState? _AudioConfigCache;

	private bool _AudioConfigInited;

	public virtual IAudioState AudioConfig
	{
		get
		{
			if (_AudioConfigInited)
			{
				return _AudioConfigCache;
			}
			_AudioConfigInited = true;
			_AudioConfigCache = IAudioState.Create(Instance.AudioConfig);
			return _AudioConfigCache;
		}
	}

	public static SetAudioState Create(ISetAudioState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetAudioState
		{
			Instance = instance.Value
		};
	}
}
