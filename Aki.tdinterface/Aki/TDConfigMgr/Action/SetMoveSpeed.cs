using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetMoveSpeed : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetMoveSpeed? FbInstance;

	protected SetMoveSpeed_SetValue? PocoInterface;

	public virtual float Speed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Speed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Speed;
		}
		set
		{
			GetOrCreatePoco().Speed = value;
		}
	}

	private SetMoveSpeed_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetMoveSpeed 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetMoveSpeed_SetValue());
	}

	public static SetMoveSpeed Create(Aki.TDConfigMgr.Action.Fb.SetMoveSpeed? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetMoveSpeed
		{
			FbInstance = instance
		};
	}

	public static SetMoveSpeed CreateFromSetValue(SetMoveSpeed_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetMoveSpeed
		{
			PocoInterface = value
		};
	}

	public SetMoveSpeed_SetValue ToSetValue()
	{
		return new SetMoveSpeed_SetValue
		{
			Speed = Speed
		};
	}
}
