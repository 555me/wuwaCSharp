using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFollowShooterResetToPlayer : IFollowShooterLeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFollowShooterResetToPlayer? FbInstance;

	protected new IFollowShooterResetToPlayer_SetValue? PocoInterface;

	public override EFollowShooterLeisureInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFollowShooterLeisureInteractType.ResetToPlayer;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFollowShooterResetToPlayer_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFollowShooterResetToPlayer 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFollowShooterResetToPlayer_SetValue());
	}

	public static IFollowShooterResetToPlayer Create(Aki.TDConfigMgr.Action.Fb.IFollowShooterResetToPlayer? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFollowShooterResetToPlayer
		{
			FbInstance = instance
		};
	}

	public static IFollowShooterResetToPlayer CreateFromSetValue(IFollowShooterResetToPlayer_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFollowShooterResetToPlayer
		{
			PocoInterface = value
		};
	}

	public new IFollowShooterResetToPlayer_SetValue ToSetValue()
	{
		return new IFollowShooterResetToPlayer_SetValue
		{
			Type = Type
		};
	}
}
