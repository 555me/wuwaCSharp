using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelDisplayItemImage : IVisualNovelDisplayItemBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelDisplayItemImage Instance;

	public override EVisualNovelDisplayItemType Type => (EVisualNovelDisplayItemType)Instance.Type;

	public virtual int DisplayImageId => Instance.DisplayImageId;

	public static IVisualNovelDisplayItemImage Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelDisplayItemImage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelDisplayItemImage
		{
			Instance = instance.Value
		};
	}
}
