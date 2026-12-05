using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorParamsChangeConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IMotorParamsChangeConfig? FbInstance;

	protected IMotorParamsChangeConfig_SetValue? PocoInterface;

	public virtual EMotorParamsChangeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMotorParamsChangeType.SpeedUp;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMotorParamsChangeConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorParamsChangeConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorParamsChangeConfig_SetValue());
	}

	public static IMotorParamsChangeConfig Create(Aki.TDConfigMgr.Action.Fb.IMotorParamsChangeConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorParamsChangeConfig
		{
			FbInstance = instance
		};
	}

	public static IMotorParamsChangeConfig CreateFromSetValue(IMotorParamsChangeConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorParamsChangeConfig
		{
			PocoInterface = value
		};
	}

	public IMotorParamsChangeConfig_SetValue ToSetValue()
	{
		return new IMotorParamsChangeConfig_SetValue
		{
			Type = Type
		};
	}
}
