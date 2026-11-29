using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISunSpiritGearPerformConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ISunSpiritGearPerformConfig? FbInstance;

	protected ISunSpiritGearPerformConfig_SetValue? PocoInterface;

	public virtual ESunSpiritGearPerformType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESunSpiritGearPerformType.ToGearRelativePos;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISunSpiritGearPerformConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISunSpiritGearPerformConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISunSpiritGearPerformConfig_SetValue());
	}

	public static ISunSpiritGearPerformConfig Create(Aki.TDConfigMgr.Component.Fb.ISunSpiritGearPerformConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISunSpiritGearPerformConfig
		{
			FbInstance = instance
		};
	}

	public static ISunSpiritGearPerformConfig CreateFromSetValue(ISunSpiritGearPerformConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISunSpiritGearPerformConfig
		{
			PocoInterface = value
		};
	}

	public ISunSpiritGearPerformConfig_SetValue ToSetValue()
	{
		return new ISunSpiritGearPerformConfig_SetValue
		{
			Type = Type
		};
	}
}
