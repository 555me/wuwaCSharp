using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFollowShooterLeaveThrowInteractionPoint : IFollowShooterLeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFollowShooterLeaveThrowInteractionPoint? FbInstance;

	protected new IFollowShooterLeaveThrowInteractionPoint_SetValue? PocoInterface;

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

	private IFollowShooterLeaveThrowInteractionPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFollowShooterLeaveThrowInteractionPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFollowShooterLeaveThrowInteractionPoint_SetValue());
	}

	public static IFollowShooterLeaveThrowInteractionPoint Create(Aki.TDConfigMgr.Action.Fb.IFollowShooterLeaveThrowInteractionPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFollowShooterLeaveThrowInteractionPoint
		{
			FbInstance = instance
		};
	}

	public static IFollowShooterLeaveThrowInteractionPoint CreateFromSetValue(IFollowShooterLeaveThrowInteractionPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFollowShooterLeaveThrowInteractionPoint
		{
			PocoInterface = value
		};
	}

	public new IFollowShooterLeaveThrowInteractionPoint_SetValue ToSetValue()
	{
		return new IFollowShooterLeaveThrowInteractionPoint_SetValue
		{
			Type = Type
		};
	}
}
