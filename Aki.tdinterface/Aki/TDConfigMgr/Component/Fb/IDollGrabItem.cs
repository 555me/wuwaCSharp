using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDollGrabItem
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDollGrabItem Instance;

	public virtual int Id => Instance.Id;

	public virtual int ItemId => Instance.ItemId;

	public static IDollGrabItem Create(Aki.UniverseEditor.Interface.Fbs.Component.IDollGrabItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDollGrabItem
		{
			Instance = instance.Value
		};
	}
}
