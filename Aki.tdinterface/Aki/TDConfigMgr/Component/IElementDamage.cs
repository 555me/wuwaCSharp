using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IElementDamage
{
	protected Aki.TDConfigMgr.Component.Fb.IElementDamage? FbInstance;

	protected IElementDamage_SetValue? PocoInterface;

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

	public virtual int? Physics
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Physics;
			}
			return PocoInterface?.Physics;
		}
		set
		{
			GetOrCreatePoco().Physics = value;
		}
	}

	public virtual int? Ice
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Ice;
			}
			return PocoInterface?.Ice;
		}
		set
		{
			GetOrCreatePoco().Ice = value;
		}
	}

	public virtual int? Fire
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Fire;
			}
			return PocoInterface?.Fire;
		}
		set
		{
			GetOrCreatePoco().Fire = value;
		}
	}

	public virtual int? Thunder
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Thunder;
			}
			return PocoInterface?.Thunder;
		}
		set
		{
			GetOrCreatePoco().Thunder = value;
		}
	}

	public virtual int? Wind
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Wind;
			}
			return PocoInterface?.Wind;
		}
		set
		{
			GetOrCreatePoco().Wind = value;
		}
	}

	public virtual int? Light
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Light;
			}
			return PocoInterface?.Light;
		}
		set
		{
			GetOrCreatePoco().Light = value;
		}
	}

	public virtual int? Dark
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Dark;
			}
			return PocoInterface?.Dark;
		}
		set
		{
			GetOrCreatePoco().Dark = value;
		}
	}

	private IElementDamage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IElementDamage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IElementDamage_SetValue());
	}

	public static IElementDamage Create(Aki.TDConfigMgr.Component.Fb.IElementDamage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IElementDamage
		{
			FbInstance = instance
		};
	}

	public static IElementDamage CreateFromSetValue(IElementDamage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IElementDamage
		{
			PocoInterface = value
		};
	}

	public IElementDamage_SetValue ToSetValue()
	{
		return new IElementDamage_SetValue
		{
			DefaultValue = DefaultValue,
			Physics = Physics,
			Ice = Ice,
			Fire = Fire,
			Thunder = Thunder,
			Wind = Wind,
			Light = Light,
			Dark = Dark
		};
	}
}
