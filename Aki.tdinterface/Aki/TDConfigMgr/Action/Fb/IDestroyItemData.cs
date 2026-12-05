using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDestroyItemData : IItemData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDestroyItemData Instance;

	public override int ItemId => Instance.ItemId;

	public override int Count => Instance.Count;

	public virtual bool IsAll => Instance.IsAll;

	public static IDestroyItemData Create(Aki.UniverseEditor.Interface.Fbs.Action.IDestroyItemData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDestroyItemData
		{
			Instance = instance.Value
		};
	}
}
