using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetTeleControl : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetTeleControl? FbInstance;

	protected SetTeleControl_SetValue? PocoInterface;

	public virtual ISetTeleControlConfig Config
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

	private SetTeleControl_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetTeleControl 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetTeleControl_SetValue());
	}

	public static SetTeleControl Create(Aki.TDConfigMgr.Action.Fb.SetTeleControl? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetTeleControl
		{
			FbInstance = instance
		};
	}

	public static SetTeleControl CreateFromSetValue(SetTeleControl_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetTeleControl
		{
			PocoInterface = value
		};
	}

	public SetTeleControl_SetValue ToSetValue()
	{
		return new SetTeleControl_SetValue
		{
			Config = Config
		};
	}
}
