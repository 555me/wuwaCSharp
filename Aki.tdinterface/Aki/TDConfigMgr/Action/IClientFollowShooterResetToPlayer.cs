using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientFollowShooterResetToPlayer : IClientFollowShooterLeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientFollowShooterResetToPlayer? FbInstance;

	protected new IClientFollowShooterResetToPlayer_SetValue? PocoInterface;

	public override EClientFollowShooterLeisureInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientFollowShooterLeisureInteractType.PlayAnimation;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IClientFollowShooterResetToPlayer_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientFollowShooterResetToPlayer 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientFollowShooterResetToPlayer_SetValue());
	}

	public static IClientFollowShooterResetToPlayer Create(Aki.TDConfigMgr.Action.Fb.IClientFollowShooterResetToPlayer? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientFollowShooterResetToPlayer
		{
			FbInstance = instance
		};
	}

	public static IClientFollowShooterResetToPlayer CreateFromSetValue(IClientFollowShooterResetToPlayer_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientFollowShooterResetToPlayer
		{
			PocoInterface = value
		};
	}

	public new IClientFollowShooterResetToPlayer_SetValue ToSetValue()
	{
		return new IClientFollowShooterResetToPlayer_SetValue
		{
			Type = Type
		};
	}
}
