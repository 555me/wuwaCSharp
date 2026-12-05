using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISkiConfig : ISportConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ISkiConfig? FbInstance;

	protected new ISkiConfig_SetValue? PocoInterface;

	public override ESportStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESportStateType.Slide;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ISkiConfigType Config
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Config;
			}
			return PocoInterface?.Config;
		}
		set
		{
			GetOrCreatePoco().Config = value;
		}
	}

	private ISkiConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISkiConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISkiConfig_SetValue());
	}

	public static ISkiConfig Create(Aki.TDConfigMgr.Action.Fb.ISkiConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISkiConfig
		{
			FbInstance = instance
		};
	}

	public static ISkiConfig CreateFromSetValue(ISkiConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISkiConfig
		{
			PocoInterface = value
		};
	}

	public new ISkiConfig_SetValue ToSetValue()
	{
		return new ISkiConfig_SetValue
		{
			Type = Type,
			Config = Config
		};
	}
}
