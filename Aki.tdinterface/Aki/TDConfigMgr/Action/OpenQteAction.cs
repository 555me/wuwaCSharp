using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class OpenQteAction : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.OpenQteAction? FbInstance;

	protected OpenQteAction_SetValue? PocoInterface;

	public virtual IOpenQteConfig Config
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

	private OpenQteAction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("OpenQteAction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new OpenQteAction_SetValue());
	}

	public static OpenQteAction Create(Aki.TDConfigMgr.Action.Fb.OpenQteAction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new OpenQteAction
		{
			FbInstance = instance
		};
	}

	public static OpenQteAction CreateFromSetValue(OpenQteAction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new OpenQteAction
		{
			PocoInterface = value
		};
	}

	public OpenQteAction_SetValue ToSetValue()
	{
		return new OpenQteAction_SetValue
		{
			Config = Config
		};
	}
}
