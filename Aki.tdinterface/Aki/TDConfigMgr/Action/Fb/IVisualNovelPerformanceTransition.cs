using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPerformanceTransition : IVisualNovelPerformanceBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceTransition Instance;

	private IVisualNovelTransitionPerformanceSolarSchool? _TransitionPerformanceConfigCache;

	private bool _TransitionPerformanceConfigInited;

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

	public virtual IVisualNovelTransitionPerformanceSolarSchool TransitionPerformanceConfig
	{
		get
		{
			if (_TransitionPerformanceConfigInited)
			{
				return _TransitionPerformanceConfigCache;
			}
			_TransitionPerformanceConfigInited = true;
			_TransitionPerformanceConfigCache = IVisualNovelTransitionPerformanceSolarSchool.Create(Instance.TransitionPerformanceConfig);
			return _TransitionPerformanceConfigCache;
		}
	}

	public static IVisualNovelPerformanceTransition Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceTransition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPerformanceTransition
		{
			Instance = instance.Value
		};
	}
}
