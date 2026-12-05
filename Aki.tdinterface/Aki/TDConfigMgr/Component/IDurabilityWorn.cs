using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDurabilityWorn
{
	protected Aki.TDConfigMgr.Component.Fb.IDurabilityWorn? FbInstance;

	protected IDurabilityWorn_SetValue? PocoInterface;

	public virtual int? SlightWear
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SlightWear;
			}
			return PocoInterface?.SlightWear;
		}
		set
		{
			GetOrCreatePoco().SlightWear = value;
		}
	}

	public virtual int? SevereWear
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SevereWear;
			}
			return PocoInterface?.SevereWear;
		}
		set
		{
			GetOrCreatePoco().SevereWear = value;
		}
	}

	private IDurabilityWorn_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDurabilityWorn 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDurabilityWorn_SetValue());
	}

	public static IDurabilityWorn Create(Aki.TDConfigMgr.Component.Fb.IDurabilityWorn? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDurabilityWorn
		{
			FbInstance = instance
		};
	}

	public static IDurabilityWorn CreateFromSetValue(IDurabilityWorn_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDurabilityWorn
		{
			PocoInterface = value
		};
	}

	public IDurabilityWorn_SetValue ToSetValue()
	{
		return new IDurabilityWorn_SetValue
		{
			SlightWear = SlightWear,
			SevereWear = SevereWear
		};
	}
}
