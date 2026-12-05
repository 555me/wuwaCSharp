using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetAreaTimeState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetAreaTimeState? FbInstance;

	protected SetAreaTimeState_SetValue? PocoInterface;

	public virtual ISetAreaTimeBase SetAreaTimeConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SetAreaTimeConfig;
			}
			return PocoInterface?.SetAreaTimeConfig;
		}
		set
		{
			GetOrCreatePoco().SetAreaTimeConfig = value;
		}
	}

	private SetAreaTimeState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetAreaTimeState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetAreaTimeState_SetValue());
	}

	public static SetAreaTimeState Create(Aki.TDConfigMgr.Action.Fb.SetAreaTimeState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetAreaTimeState
		{
			FbInstance = instance
		};
	}

	public static SetAreaTimeState CreateFromSetValue(SetAreaTimeState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetAreaTimeState
		{
			PocoInterface = value
		};
	}

	public SetAreaTimeState_SetValue ToSetValue()
	{
		return new SetAreaTimeState_SetValue
		{
			SetAreaTimeConfig = SetAreaTimeConfig
		};
	}
}
