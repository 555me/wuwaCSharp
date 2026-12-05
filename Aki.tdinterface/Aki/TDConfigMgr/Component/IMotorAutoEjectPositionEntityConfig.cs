using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMotorAutoEjectPositionEntityConfig : IMotorAutoEjectConfigBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IMotorAutoEjectPositionEntityConfig? FbInstance;

	protected new IMotorAutoEjectPositionEntityConfig_SetValue? PocoInterface;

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

	private IMotorAutoEjectPositionEntityConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorAutoEjectPositionEntityConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorAutoEjectPositionEntityConfig_SetValue());
	}

	public static IMotorAutoEjectPositionEntityConfig Create(Aki.TDConfigMgr.Component.Fb.IMotorAutoEjectPositionEntityConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorAutoEjectPositionEntityConfig
		{
			FbInstance = instance
		};
	}

	public static IMotorAutoEjectPositionEntityConfig CreateFromSetValue(IMotorAutoEjectPositionEntityConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorAutoEjectPositionEntityConfig
		{
			PocoInterface = value
		};
	}

	public new IMotorAutoEjectPositionEntityConfig_SetValue ToSetValue()
	{
		return new IMotorAutoEjectPositionEntityConfig_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}
