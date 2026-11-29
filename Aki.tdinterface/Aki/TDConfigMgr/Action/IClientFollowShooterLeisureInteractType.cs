using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientFollowShooterLeisureInteractType
{
	protected Aki.TDConfigMgr.Action.Fb.IClientFollowShooterLeisureInteractType? FbInstance;

	protected IClientFollowShooterLeisureInteractType_SetValue? PocoInterface;

	public virtual EClientFollowShooterLeisureInteractType Type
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

	private IClientFollowShooterLeisureInteractType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientFollowShooterLeisureInteractType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientFollowShooterLeisureInteractType_SetValue());
	}

	public static IClientFollowShooterLeisureInteractType Create(Aki.TDConfigMgr.Action.Fb.IClientFollowShooterLeisureInteractType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientFollowShooterLeisureInteractType
		{
			FbInstance = instance
		};
	}

	public static IClientFollowShooterLeisureInteractType CreateFromSetValue(IClientFollowShooterLeisureInteractType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientFollowShooterLeisureInteractType
		{
			PocoInterface = value
		};
	}

	public IClientFollowShooterLeisureInteractType_SetValue ToSetValue()
	{
		return new IClientFollowShooterLeisureInteractType_SetValue
		{
			Type = Type
		};
	}
}
