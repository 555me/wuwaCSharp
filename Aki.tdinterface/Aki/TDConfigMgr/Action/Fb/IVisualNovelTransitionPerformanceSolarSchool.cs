using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelTransitionPerformanceSolarSchool : IVisualNovelTransitionPerformanceConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelTransitionPerformanceSolarSchool Instance;

	private Aki.TDConfigMgr.Action.IVisualNovelTransitionConfigBase _TransitionConfigCache;

	private bool _TransitionConfigInited;

	public override EVisualNovelSubType Type => (EVisualNovelSubType)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.IVisualNovelTransitionConfigBase TransitionConfig
	{
		get
		{
			if (_TransitionConfigInited)
			{
				return _TransitionConfigCache;
			}
			_TransitionConfigInited = true;
			_TransitionConfigCache = ActionReadHelper.ReadIVisualNovelTransitionPerformanceSolarSchool_TransitionConfig(Instance);
			return _TransitionConfigCache;
		}
	}

	public static IVisualNovelTransitionPerformanceSolarSchool Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelTransitionPerformanceSolarSchool? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelTransitionPerformanceSolarSchool
		{
			Instance = instance.Value
		};
	}
}
