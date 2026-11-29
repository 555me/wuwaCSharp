using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILimitPlayerOption
{
	protected Aki.TDConfigMgr.Action.Fb.ILimitPlayerOption? FbInstance;

	protected ILimitPlayerOption_SetValue? PocoInterface;

	public virtual ELimitPlayOperation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELimitPlayOperation.AllowCamera;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILimitPlayerOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILimitPlayerOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILimitPlayerOption_SetValue());
	}

	public static ILimitPlayerOption Create(Aki.TDConfigMgr.Action.Fb.ILimitPlayerOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILimitPlayerOption
		{
			FbInstance = instance
		};
	}

	public static ILimitPlayerOption CreateFromSetValue(ILimitPlayerOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILimitPlayerOption
		{
			PocoInterface = value
		};
	}

	public ILimitPlayerOption_SetValue ToSetValue()
	{
		return new ILimitPlayerOption_SetValue
		{
			Type = Type
		};
	}
}
