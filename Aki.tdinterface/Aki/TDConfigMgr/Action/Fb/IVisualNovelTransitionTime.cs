using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelTransitionTime : IVisualNovelTransitionConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelTransitionTime Instance;

	private IVisualNovelDate? _EndDateCache;

	private bool _EndDateInited;

	public override EVisualNovelTransitionType Type => (EVisualNovelTransitionType)Instance.Type;

	public virtual IVisualNovelDate? EndDate
	{
		get
		{
			if (_EndDateInited)
			{
				return _EndDateCache;
			}
			_EndDateInited = true;
			_EndDateCache = IVisualNovelDate.Create(Instance.EndDate);
			return _EndDateCache;
		}
	}

	public virtual int EndPeriodId => Instance.EndPeriodId;

	public virtual bool? IsFullScreen
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsFullScreen;
		}
	}

	public static IVisualNovelTransitionTime Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelTransitionTime? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelTransitionTime
		{
			Instance = instance.Value
		};
	}
}
