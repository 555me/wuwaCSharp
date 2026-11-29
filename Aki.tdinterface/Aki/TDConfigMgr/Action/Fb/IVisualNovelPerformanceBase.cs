using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPerformanceBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceBase Instance;

	public virtual EVisualNovelPerformanceType Type => (EVisualNovelPerformanceType)Instance.Type;

	public virtual float? StartTime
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

	public static IVisualNovelPerformanceBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPerformanceBase
		{
			Instance = instance.Value
		};
	}
}
