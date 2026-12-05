using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelTransitionConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelTransitionConfigBase Instance;

	public virtual EVisualNovelTransitionType Type => (EVisualNovelTransitionType)Instance.Type;

	public static IVisualNovelTransitionConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelTransitionConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelTransitionConfigBase
		{
			Instance = instance.Value
		};
	}
}
