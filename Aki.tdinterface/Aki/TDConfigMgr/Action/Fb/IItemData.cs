using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IItemData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IItemData Instance;

	public virtual int ItemId => Instance.ItemId;

	public virtual int Count => Instance.Count;

	public static IItemData Create(Aki.UniverseEditor.Interface.Fbs.Action.IItemData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IItemData
		{
			Instance = instance.Value
		};
	}
}
