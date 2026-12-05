using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDarkTideDropItemWeapon : IDarkTideDropItemBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDarkTideDropItemWeapon Instance;

	public override EDarkTideDropItemType Type => (EDarkTideDropItemType)Instance.Type;

	public static IDarkTideDropItemWeapon Create(Aki.UniverseEditor.Interface.Fbs.Component.IDarkTideDropItemWeapon? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideDropItemWeapon
		{
			Instance = instance.Value
		};
	}
}
