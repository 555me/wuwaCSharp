using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelTransitionPerformanceConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelTransitionPerformanceConfigBase Instance;

	public virtual EVisualNovelSubType Type => (EVisualNovelSubType)Instance.Type;

	public static IVisualNovelTransitionPerformanceConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelTransitionPerformanceConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelTransitionPerformanceConfigBase
		{
			Instance = instance.Value
		};
	}
}
