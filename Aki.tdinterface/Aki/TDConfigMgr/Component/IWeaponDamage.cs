using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWeaponDamage
{
	protected Aki.TDConfigMgr.Component.Fb.IWeaponDamage? FbInstance;

	protected IWeaponDamage_SetValue? PocoInterface;

	public virtual int DefaultValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DefaultValue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DefaultValue;
		}
		set
		{
			GetOrCreatePoco().DefaultValue = value;
		}
	}

	public virtual int? GreatSword
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GreatSword;
			}
			return PocoInterface?.GreatSword;
		}
		set
		{
			GetOrCreatePoco().GreatSword = value;
		}
	}

	public virtual int? Dagger
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Dagger;
			}
			return PocoInterface?.Dagger;
		}
		set
		{
			GetOrCreatePoco().Dagger = value;
		}
	}

	public virtual int? Pistol
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Pistol;
			}
			return PocoInterface?.Pistol;
		}
		set
		{
			GetOrCreatePoco().Pistol = value;
		}
	}

	public virtual int? Pugilism
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Pugilism;
			}
			return PocoInterface?.Pugilism;
		}
		set
		{
			GetOrCreatePoco().Pugilism = value;
		}
	}

	public virtual int? Ring
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Ring;
			}
			return PocoInterface?.Ring;
		}
		set
		{
			GetOrCreatePoco().Ring = value;
		}
	}

	private IWeaponDamage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWeaponDamage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWeaponDamage_SetValue());
	}

	public static IWeaponDamage Create(Aki.TDConfigMgr.Component.Fb.IWeaponDamage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWeaponDamage
		{
			FbInstance = instance
		};
	}

	public static IWeaponDamage CreateFromSetValue(IWeaponDamage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWeaponDamage
		{
			PocoInterface = value
		};
	}

	public IWeaponDamage_SetValue ToSetValue()
	{
		return new IWeaponDamage_SetValue
		{
			DefaultValue = DefaultValue,
			GreatSword = GreatSword,
			Dagger = Dagger,
			Pistol = Pistol,
			Pugilism = Pugilism,
			Ring = Ring
		};
	}
}
