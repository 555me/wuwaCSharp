using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class WeaponComponent : IComponentBase
{
	private IWeaponComponent Instance;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual int WeaponId => Instance.WeaponId;

	public static WeaponComponent Create(IWeaponComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new WeaponComponent
		{
			Instance = instance.Value
		};
	}
}
