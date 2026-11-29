using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMotorAutoEjectNextHookConfig : IMotorAutoEjectConfigBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IMotorAutoEjectNextHookConfig? FbInstance;

	protected new IMotorAutoEjectNextHookConfig_SetValue? PocoInterface;

	public override EMotorAutoEjectType Type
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

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	private IMotorAutoEjectNextHookConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorAutoEjectNextHookConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorAutoEjectNextHookConfig_SetValue());
	}

	public static IMotorAutoEjectNextHookConfig Create(Aki.TDConfigMgr.Component.Fb.IMotorAutoEjectNextHookConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorAutoEjectNextHookConfig
		{
			FbInstance = instance
		};
	}

	public static IMotorAutoEjectNextHookConfig CreateFromSetValue(IMotorAutoEjectNextHookConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorAutoEjectNextHookConfig
		{
			PocoInterface = value
		};
	}

	public new IMotorAutoEjectNextHookConfig_SetValue ToSetValue()
	{
		return new IMotorAutoEjectNextHookConfig_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}
