using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDollGrabStandbyPoolItem
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDollGrabStandbyPoolItem Instance;

	public virtual int UniqueId => Instance.UniqueId;

	public virtual int ItemId => Instance.ItemId;

	public static IDollGrabStandbyPoolItem Create(Aki.UniverseEditor.Interface.Fbs.Component.IDollGrabStandbyPoolItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDollGrabStandbyPoolItem
		{
			Instance = instance.Value
		};
	}
}
