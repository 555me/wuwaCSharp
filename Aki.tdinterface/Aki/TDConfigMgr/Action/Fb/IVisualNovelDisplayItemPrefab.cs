using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelDisplayItemPrefab : IVisualNovelDisplayItemBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelDisplayItemPrefab Instance;

	public override EVisualNovelDisplayItemType Type => (EVisualNovelDisplayItemType)Instance.Type;

	public virtual int PrefabId => Instance.PrefabId;

	public static IVisualNovelDisplayItemPrefab Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelDisplayItemPrefab? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelDisplayItemPrefab
		{
			Instance = instance.Value
		};
	}
}
