using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class Destroy : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.Destroy? FbInstance;

	protected Destroy_SetValue? PocoInterface;

	public virtual bool? DelayDestroy
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayDestroy;
			}
			return PocoInterface?.DelayDestroy;
		}
		set
		{
			GetOrCreatePoco().DelayDestroy = value;
		}
	}

	private Destroy_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("Destroy 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new Destroy_SetValue());
	}

	public static Destroy Create(Aki.TDConfigMgr.Action.Fb.Destroy? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new Destroy
		{
			FbInstance = instance
		};
	}

	public static Destroy CreateFromSetValue(Destroy_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new Destroy
		{
			PocoInterface = value
		};
	}

	public Destroy_SetValue ToSetValue()
	{
		return new Destroy_SetValue
		{
			DelayDestroy = DelayDestroy
		};
	}
}
