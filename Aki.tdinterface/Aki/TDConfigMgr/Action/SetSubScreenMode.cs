using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetSubScreenMode : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetSubScreenMode? FbInstance;

	protected SetSubScreenMode_SetValue? PocoInterface;

	public virtual ISubScreenModeConfig Config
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

	private SetSubScreenMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetSubScreenMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetSubScreenMode_SetValue());
	}

	public static SetSubScreenMode Create(Aki.TDConfigMgr.Action.Fb.SetSubScreenMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetSubScreenMode
		{
			FbInstance = instance
		};
	}

	public static SetSubScreenMode CreateFromSetValue(SetSubScreenMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetSubScreenMode
		{
			PocoInterface = value
		};
	}

	public SetSubScreenMode_SetValue ToSetValue()
	{
		return new SetSubScreenMode_SetValue
		{
			Config = Config
		};
	}
}
