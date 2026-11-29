using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDarkTideDropItemBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDarkTideDropItemBase Instance;

	public virtual EDarkTideDropItemType Type => (EDarkTideDropItemType)Instance.Type;

	public static IDarkTideDropItemBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IDarkTideDropItemBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideDropItemBase
		{
			Instance = instance.Value
		};
	}
}
