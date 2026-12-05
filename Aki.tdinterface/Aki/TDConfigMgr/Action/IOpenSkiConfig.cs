using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IOpenSkiConfig : ISkiConfigType
{
	protected new Aki.TDConfigMgr.Action.Fb.IOpenSkiConfig? FbInstance;

	protected new IOpenSkiConfig_SetValue? PocoInterface;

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

	public virtual string SkiConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkiConfig;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SkiConfig;
		}
		set
		{
			GetOrCreatePoco().SkiConfig = value;
		}
	}

	private IOpenSkiConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOpenSkiConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOpenSkiConfig_SetValue());
	}

	public static IOpenSkiConfig Create(Aki.TDConfigMgr.Action.Fb.IOpenSkiConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOpenSkiConfig
		{
			FbInstance = instance
		};
	}

	public static IOpenSkiConfig CreateFromSetValue(IOpenSkiConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOpenSkiConfig
		{
			PocoInterface = value
		};
	}

	public new IOpenSkiConfig_SetValue ToSetValue()
	{
		return new IOpenSkiConfig_SetValue
		{
			Type = Type,
			Target = Target,
			SkiConfig = SkiConfig
		};
	}
}
