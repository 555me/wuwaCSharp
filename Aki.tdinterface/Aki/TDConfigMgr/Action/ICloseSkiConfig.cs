using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICloseSkiConfig : ISkiConfigType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICloseSkiConfig? FbInstance;

	protected new ICloseSkiConfig_SetValue? PocoInterface;

	public override ESkiConfig Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESkiConfig.Open;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override ITargetEntityType Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			return PocoInterface?.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	private ICloseSkiConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICloseSkiConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICloseSkiConfig_SetValue());
	}

	public static ICloseSkiConfig Create(Aki.TDConfigMgr.Action.Fb.ICloseSkiConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICloseSkiConfig
		{
			FbInstance = instance
		};
	}

	public static ICloseSkiConfig CreateFromSetValue(ICloseSkiConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICloseSkiConfig
		{
			PocoInterface = value
		};
	}

	public new ICloseSkiConfig_SetValue ToSetValue()
	{
		return new ICloseSkiConfig_SetValue
		{
			Type = Type,
			Target = Target
		};
	}
}
