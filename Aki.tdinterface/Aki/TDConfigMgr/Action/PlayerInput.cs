using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PlayerInput : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PlayerInput? FbInstance;

	protected PlayerInput_SetValue? PocoInterface;

	public virtual EPlayerInputType Input
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Input;
			}
			if (PocoInterface == null)
			{
				return (EPlayerInputType)0;
			}
			return PocoInterface.Input;
		}
		set
		{
			GetOrCreatePoco().Input = value;
		}
	}

	private PlayerInput_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PlayerInput 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PlayerInput_SetValue());
	}

	public static PlayerInput Create(Aki.TDConfigMgr.Action.Fb.PlayerInput? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PlayerInput
		{
			FbInstance = instance
		};
	}

	public static PlayerInput CreateFromSetValue(PlayerInput_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PlayerInput
		{
			PocoInterface = value
		};
	}

	public PlayerInput_SetValue ToSetValue()
	{
		return new PlayerInput_SetValue
		{
			Input = Input
		};
	}
}
