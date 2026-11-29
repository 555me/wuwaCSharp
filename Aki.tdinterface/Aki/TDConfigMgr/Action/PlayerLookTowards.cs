using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PlayerLookTowards : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PlayerLookTowards? FbInstance;

	protected PlayerLookTowards_SetValue? PocoInterface;

	public virtual ICharacterLookAtData Target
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

	private PlayerLookTowards_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PlayerLookTowards 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PlayerLookTowards_SetValue());
	}

	public static PlayerLookTowards Create(Aki.TDConfigMgr.Action.Fb.PlayerLookTowards? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PlayerLookTowards
		{
			FbInstance = instance
		};
	}

	public static PlayerLookTowards CreateFromSetValue(PlayerLookTowards_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PlayerLookTowards
		{
			PocoInterface = value
		};
	}

	public PlayerLookTowards_SetValue ToSetValue()
	{
		return new PlayerLookTowards_SetValue
		{
			Target = Target
		};
	}
}
