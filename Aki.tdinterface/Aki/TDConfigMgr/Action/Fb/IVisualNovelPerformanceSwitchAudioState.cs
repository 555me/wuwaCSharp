using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPerformanceSwitchAudioState : IVisualNovelPerformanceBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceSwitchAudioState Instance;

	private IAudioState? _AudioStateCache;

	private bool _AudioStateInited;

	public override EVisualNovelPerformanceType Type => (EVisualNovelPerformanceType)Instance.Type;

	public override float? StartTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.StartTime;
		}
	}

	public virtual IAudioState AudioState
	{
		get
		{
			if (_AudioStateInited)
			{
				return _AudioStateCache;
			}
			_AudioStateInited = true;
			_AudioStateCache = IAudioState.Create(Instance.AudioState);
			return _AudioStateCache;
		}
	}

	public static IVisualNovelPerformanceSwitchAudioState Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceSwitchAudioState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPerformanceSwitchAudioState
		{
			Instance = instance.Value
		};
	}
}
