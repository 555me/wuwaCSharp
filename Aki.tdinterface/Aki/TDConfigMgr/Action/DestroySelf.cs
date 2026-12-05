using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DestroySelf : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DestroySelf? FbInstance;

	protected DestroySelf_SetValue? PocoInterface;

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

	private DestroySelf_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DestroySelf 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DestroySelf_SetValue());
	}

	public static DestroySelf Create(Aki.TDConfigMgr.Action.Fb.DestroySelf? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DestroySelf
		{
			FbInstance = instance
		};
	}

	public static DestroySelf CreateFromSetValue(DestroySelf_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DestroySelf
		{
			PocoInterface = value
		};
	}

	public DestroySelf_SetValue ToSetValue()
	{
		return new DestroySelf_SetValue
		{
			DelayDestroy = DelayDestroy
		};
	}
}
