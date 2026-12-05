using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDarkTideDropItemItem : IDarkTideDropItemBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDarkTideDropItemItem Instance;

	public override EDarkTideDropItemType Type => (EDarkTideDropItemType)Instance.Type;

	public static IDarkTideDropItemItem Create(Aki.UniverseEditor.Interface.Fbs.Component.IDarkTideDropItemItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideDropItemItem
		{
			Instance = instance.Value
		};
	}
}
