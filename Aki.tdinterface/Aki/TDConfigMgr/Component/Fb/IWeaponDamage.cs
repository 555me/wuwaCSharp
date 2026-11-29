using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWeaponDamage
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWeaponDamage Instance;

	public virtual int DefaultValue => Instance.DefaultValue;

	public virtual int? GreatSword
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.GreatSword;
		}
	}

	public virtual int? Dagger
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.Dagger;
		}
	}

	public virtual int? Pistol
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.Pistol;
		}
	}

	public virtual int? Pugilism
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.Pugilism;
		}
	}

	public virtual int? Ring
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.Ring;
		}
	}

	public static IWeaponDamage Create(Aki.UniverseEditor.Interface.Fbs.Component.IWeaponDamage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWeaponDamage
		{
			Instance = instance.Value
		};
	}
}
