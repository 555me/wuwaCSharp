using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMotorAutoEjectConfigBase
{
	protected Aki.TDConfigMgr.Component.Fb.IMotorAutoEjectConfigBase? FbInstance;

	protected IMotorAutoEjectConfigBase_SetValue? PocoInterface;

	public virtual EMotorAutoEjectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMotorAutoEjectType.NextHook;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMotorAutoEjectConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorAutoEjectConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorAutoEjectConfigBase_SetValue());
	}

	public static IMotorAutoEjectConfigBase Create(Aki.TDConfigMgr.Component.Fb.IMotorAutoEjectConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorAutoEjectConfigBase
		{
			FbInstance = instance
		};
	}

	public static IMotorAutoEjectConfigBase CreateFromSetValue(IMotorAutoEjectConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorAutoEjectConfigBase
		{
			PocoInterface = value
		};
	}

	public IMotorAutoEjectConfigBase_SetValue ToSetValue()
	{
		return new IMotorAutoEjectConfigBase_SetValue
		{
			Type = Type
		};
	}
}
