using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFollowShooterLeisureInteractType
{
	protected Aki.TDConfigMgr.Action.Fb.IFollowShooterLeisureInteractType? FbInstance;

	protected IFollowShooterLeisureInteractType_SetValue? PocoInterface;

	public virtual EFollowShooterLeisureInteractType Type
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

	private IFollowShooterLeisureInteractType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFollowShooterLeisureInteractType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFollowShooterLeisureInteractType_SetValue());
	}

	public static IFollowShooterLeisureInteractType Create(Aki.TDConfigMgr.Action.Fb.IFollowShooterLeisureInteractType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFollowShooterLeisureInteractType
		{
			FbInstance = instance
		};
	}

	public static IFollowShooterLeisureInteractType CreateFromSetValue(IFollowShooterLeisureInteractType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFollowShooterLeisureInteractType
		{
			PocoInterface = value
		};
	}

	public IFollowShooterLeisureInteractType_SetValue ToSetValue()
	{
		return new IFollowShooterLeisureInteractType_SetValue
		{
			Type = Type
		};
	}
}
