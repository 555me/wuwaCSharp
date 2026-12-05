using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelBackgroundBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelBackgroundBase Instance;

	public virtual EVisualNovelBackgroundType Type => (EVisualNovelBackgroundType)Instance.Type;

	public static IVisualNovelBackgroundBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelBackgroundBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelBackgroundBase
		{
			Instance = instance.Value
		};
	}
}
