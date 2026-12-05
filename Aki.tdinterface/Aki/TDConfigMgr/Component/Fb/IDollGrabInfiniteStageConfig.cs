using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDollGrabInfiniteStageConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDollGrabInfiniteStageConfig Instance;

	private IDollGrabStageAudioState? _AudioStateCache;

	private bool _AudioStateInited;

	public virtual float Duration => Instance.Duration;

	public virtual IDollGrabStageAudioState? AudioState
	{
		get
		{
			if (_AudioStateInited)
			{
				return _AudioStateCache;
			}
			_AudioStateInited = true;
			_AudioStateCache = IDollGrabStageAudioState.Create(Instance.AudioState);
			return _AudioStateCache;
		}
	}

	public static IDollGrabInfiniteStageConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IDollGrabInfiniteStageConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDollGrabInfiniteStageConfig
		{
			Instance = instance.Value
		};
	}
}
