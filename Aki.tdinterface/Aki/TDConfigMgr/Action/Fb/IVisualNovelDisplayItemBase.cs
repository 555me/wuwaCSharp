using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelDisplayItemBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelDisplayItemBase Instance;

	public virtual EVisualNovelDisplayItemType Type => (EVisualNovelDisplayItemType)Instance.Type;

	public static IVisualNovelDisplayItemBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelDisplayItemBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelDisplayItemBase
		{
			Instance = instance.Value
		};
	}
}
