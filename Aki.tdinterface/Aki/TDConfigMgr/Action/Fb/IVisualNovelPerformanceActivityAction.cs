using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPerformanceActivityAction : IVisualNovelPerformanceBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceActivityAction Instance;

	private IVisualNovelActivityActionSolarSchool? _ActivityActionConfigCache;

	private bool _ActivityActionConfigInited;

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

	public virtual IVisualNovelActivityActionSolarSchool ActivityActionConfig
	{
		get
		{
			if (_ActivityActionConfigInited)
			{
				return _ActivityActionConfigCache;
			}
			_ActivityActionConfigInited = true;
			_ActivityActionConfigCache = IVisualNovelActivityActionSolarSchool.Create(Instance.ActivityActionConfig);
			return _ActivityActionConfigCache;
		}
	}

	public static IVisualNovelPerformanceActivityAction Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceActivityAction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPerformanceActivityAction
		{
			Instance = instance.Value
		};
	}
}
