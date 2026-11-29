using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnableFunction : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnableFunction? FbInstance;

	protected EnableFunction_SetValue? PocoInterface;

	public virtual EEnableFunctionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnableFunctionType.TeleportDungeon;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private EnableFunction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EnableFunction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EnableFunction_SetValue());
	}

	public static EnableFunction Create(Aki.TDConfigMgr.Action.Fb.EnableFunction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnableFunction
		{
			FbInstance = instance
		};
	}

	public static EnableFunction CreateFromSetValue(EnableFunction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnableFunction
		{
			PocoInterface = value
		};
	}

	public EnableFunction_SetValue ToSetValue()
	{
		return new EnableFunction_SetValue
		{
			Type = Type
		};
	}
}
