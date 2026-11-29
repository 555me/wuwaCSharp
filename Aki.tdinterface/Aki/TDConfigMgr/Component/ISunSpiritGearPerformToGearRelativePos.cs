using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISunSpiritGearPerformToGearRelativePos : ISunSpiritGearPerformConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.ISunSpiritGearPerformToGearRelativePos? FbInstance;

	protected new ISunSpiritGearPerformToGearRelativePos_SetValue? PocoInterface;

	public override ESunSpiritGearPerformType Type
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

	private ISunSpiritGearPerformToGearRelativePos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISunSpiritGearPerformToGearRelativePos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISunSpiritGearPerformToGearRelativePos_SetValue());
	}

	public static ISunSpiritGearPerformToGearRelativePos Create(Aki.TDConfigMgr.Component.Fb.ISunSpiritGearPerformToGearRelativePos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISunSpiritGearPerformToGearRelativePos
		{
			FbInstance = instance
		};
	}

	public static ISunSpiritGearPerformToGearRelativePos CreateFromSetValue(ISunSpiritGearPerformToGearRelativePos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISunSpiritGearPerformToGearRelativePos
		{
			PocoInterface = value
		};
	}

	public new ISunSpiritGearPerformToGearRelativePos_SetValue ToSetValue()
	{
		return new ISunSpiritGearPerformToGearRelativePos_SetValue
		{
			Type = Type
		};
	}
}
