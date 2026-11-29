using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class WeaponComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.WeaponComponent? FbInstance;

	protected new WeaponComponent_SetValue? PocoInterface;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual int WeaponId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WeaponId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.WeaponId;
		}
		set
		{
			GetOrCreatePoco().WeaponId = value;
		}
	}

	private WeaponComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("WeaponComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new WeaponComponent_SetValue());
	}

	public static WeaponComponent Create(Aki.TDConfigMgr.Component.Fb.WeaponComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new WeaponComponent
		{
			FbInstance = instance
		};
	}

	public static WeaponComponent CreateFromSetValue(WeaponComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new WeaponComponent
		{
			PocoInterface = value
		};
	}

	public new WeaponComponent_SetValue ToSetValue()
	{
		return new WeaponComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			WeaponId = WeaponId
		};
	}
}
