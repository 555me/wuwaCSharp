using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelDisplayItemClose : IVisualNovelDisplayItemBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelDisplayItemClose Instance;

	public override EVisualNovelDisplayItemType Type => (EVisualNovelDisplayItemType)Instance.Type;

	public static IVisualNovelDisplayItemClose Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelDisplayItemClose? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelDisplayItemClose
		{
			Instance = instance.Value
		};
	}
}
